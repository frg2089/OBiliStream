using System.Diagnostics;

using Microsoft.Extensions.Logging;

using OBiliStream.BiliApi;
using OBiliStream.BiliApi.Apis;
using OBiliStream.BiliApi.Models;

using OBSharp.Interop.OBS.Frontend;
using OBSharp.Interop.Qt;

namespace OBiliStream.UI;

public sealed partial class RoomEditDialog(BiliApiClient client, ILogger<RoomEditDialog> logger) : IDisposable
{
    private QWidget? _parent;
    private QDialog? _dialog;
    private QVBoxLayout? _layout;
    private QLineEdit? _titleEdit;
    private QComboBox? _parentCombo;
    private QComboBox? _areaCombo;
    private QLabel? _statusLabel;
    private QPushButton? _saveButton;

    private IReadOnlyList<LiveAreaCategory>? _categories;
    private long _roomId;
    private bool _disposed;

    public event Action? RoomUpdated;

    public async void Show(long roomId, string currentTitle, long currentParentAreaId, long currentAreaId)
    {
        _roomId = roomId;

        if (_dialog is null)
        {
            nint mainWindow = ObsFrontend.GetMainWindow();
            _parent = mainWindow is 0 ? null : new QWidget(mainWindow, ownsHandle: false);
            _dialog = new(_parent ?? QWidget.Null, QFlags.Zero, ownsHandle: false);

            var widget = _dialog.As<QWidget>();
            widget.WindowTitle = "编辑直播间信息";
            widget.Resize(360, 260);

            _layout = new(widget, ownsHandle: false);

            var titleLabel = new QLabel("直播间标题", widget, QFlags.Zero, false);
            _titleEdit = new(widget, ownsHandle: false);

            var parentLabel = new QLabel("父分区", widget, QFlags.Zero, false);
            _parentCombo = new(widget, ownsHandle: false);
            _parentCombo.CurrentIndexChanged += OnParentCategoryChanged;

            var areaLabel = new QLabel("子分区", widget, QFlags.Zero, false);
            _areaCombo = new(widget, ownsHandle: false);

            _statusLabel = new(widget, QFlags.Zero, false)
            {
                WordWrap = true
            };
            _statusLabel.As<QWidget>().Hide();

            _saveButton = new("保存", widget, ownsHandle: false);
            _saveButton.As<QAbstractButton>().Clicked += OnSaveClicked;

            _layout.As<QLayout>().AddWidget(titleLabel.As<QWidget>());
            _layout.As<QLayout>().AddWidget(_titleEdit.As<QWidget>());
            _layout.As<QLayout>().AddWidget(parentLabel.As<QWidget>());
            _layout.As<QLayout>().AddWidget(_parentCombo.As<QWidget>());
            _layout.As<QLayout>().AddWidget(areaLabel.As<QWidget>());
            _layout.As<QLayout>().AddWidget(_areaCombo.As<QWidget>());
            _layout.As<QLayout>().AddWidget(_statusLabel.As<QWidget>());
            _layout.As<QLayout>().AddWidget(_saveButton.As<QWidget>());
        }

        Debug.Assert(_titleEdit is not null);
        Debug.Assert(_statusLabel is not null);

        _titleEdit.Text = currentTitle;
        _statusLabel.As<QWidget>().Hide();

        var dialogWidget = _dialog.As<QWidget>();
        dialogWidget.Show();
        dialogWidget.Raise();
        dialogWidget.ActivateWindow();

        await LoadAreasAsync(currentParentAreaId, currentAreaId);
    }

    private async Task LoadAreasAsync(long currentParentAreaId, long currentAreaId)
    {
        Debug.Assert(_parentCombo is not null);
        Debug.Assert(_areaCombo is not null);
        Debug.Assert(_statusLabel is not null);
        Debug.Assert(_saveButton is not null);

        _saveButton.As<QWidget>().SetEnabled(false);
        try
        {
            _categories ??= await client.GetAreasAsync();

            _parentCombo.Clear();
            using var emptyVariant = new QVariant(0);
            int selectedParentIndex = 0;
            for (int i = 0; i < _categories.Count; i++)
            {
                _parentCombo.AddItem(_categories[i].Name, emptyVariant);
                if (_categories[i].Id == currentParentAreaId)
                    selectedParentIndex = i;
            }

            if (_categories.Count > 0)
            {
                _parentCombo.CurrentIndex = selectedParentIndex;
                PopulateChildAreas(selectedParentIndex, currentAreaId);
            }

            _saveButton.As<QWidget>().SetEnabled(true);
        }
        catch (Exception ex)
        {
            LogLoadAreasFailed(ex);
            _statusLabel.Text = $"加载分区失败：{ex.Message}";
            _statusLabel.As<QWidget>().Show();
        }
    }

    private void OnParentCategoryChanged(object? sender, QComboBoxCurrentIndexChangedEventArgs e)
    {
        Debug.Assert(_parentCombo is not null);
        PopulateChildAreas(_parentCombo.CurrentIndex, targetAreaId: 0);
    }

    private void PopulateChildAreas(int parentIndex, long targetAreaId)
    {
        if (_categories is null || _areaCombo is null)
            return;

        if (parentIndex < 0 || parentIndex >= _categories.Count)
            return;

        _areaCombo.Clear();
        using var emptyVariant = new QVariant(0);
        var list = _categories[parentIndex].List;
        int selectedIndex = 0;
        for (int i = 0; i < list.Count; i++)
        {
            _areaCombo.AddItem(list[i].Name, emptyVariant);
            if (long.TryParse(list[i].Id, out long id) && id == targetAreaId)
                selectedIndex = i;
        }

        if (list.Count > 0)
            _areaCombo.CurrentIndex = selectedIndex;
    }

    private async void OnSaveClicked(object? sender, QAbstractButtonClickedEventArgs e)
    {
        Debug.Assert(_titleEdit is not null);
        Debug.Assert(_parentCombo is not null);
        Debug.Assert(_areaCombo is not null);
        Debug.Assert(_statusLabel is not null);
        Debug.Assert(_saveButton is not null);

        if (_categories is null)
            return;

        int parentIndex = _parentCombo.CurrentIndex;
        int areaIndex = _areaCombo.CurrentIndex;
        if (parentIndex < 0 || parentIndex >= _categories.Count)
            return;

        var areas = _categories[parentIndex].List;
        if (areaIndex < 0 || areaIndex >= areas.Count)
            return;

        if (!long.TryParse(areas[areaIndex].Id, out long areaId))
            return;

        string title = _titleEdit.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(title))
        {
            _statusLabel.Text = "直播间标题不能为空。";
            _statusLabel.As<QWidget>().Show();
            return;
        }

        _saveButton.As<QWidget>().SetEnabled(false);
        _statusLabel.Text = "正在保存…";
        _statusLabel.As<QWidget>().Show();

        try
        {
            await client.UpdateRoomAsync(_roomId, title, areaId);
            LogRoomUpdated(_roomId, title, areaId);
            _dialog?.As<QWidget>().Hide();
            RoomUpdated?.Invoke();
        }
        catch (Exception ex)
        {
            LogUpdateRoomFailed(ex);
            _statusLabel.Text = $"保存失败：{ex.Message}";
            _statusLabel.As<QWidget>().Show();
        }
        finally
        {
            _saveButton.As<QWidget>().SetEnabled(true);
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        if (_parentCombo is not null)
        {
            _parentCombo.CurrentIndexChanged -= OnParentCategoryChanged;
            _parentCombo.Dispose();
            _parentCombo = null;
        }

        if (_saveButton is not null)
        {
            _saveButton.As<QAbstractButton>().Clicked -= OnSaveClicked;
            _saveButton.Dispose();
            _saveButton = null;
        }

        _areaCombo?.Dispose();
        _areaCombo = null;
        _titleEdit?.Dispose();
        _titleEdit = null;
        _statusLabel?.Dispose();
        _statusLabel = null;
        _layout?.Dispose();
        _layout = null;
        _dialog?.Dispose();
        _dialog = null;
        _parent?.Dispose();
        _parent = null;

        GC.SuppressFinalize(this);
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "加载 B 站直播分区列表失败")]
    private partial void LogLoadAreasFailed(Exception exception);

    [LoggerMessage(Level = LogLevel.Information, Message = "已更新直播间信息（房间：{RoomId}，标题：{Title}，分区：{AreaId}）")]
    private partial void LogRoomUpdated(long roomId, string title, long areaId);

    [LoggerMessage(Level = LogLevel.Error, Message = "更新 B 站直播间信息失败")]
    private partial void LogUpdateRoomFailed(Exception exception);
}
