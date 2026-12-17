using System.Text.Json.Serialization;

namespace OBiliStream.BiliApi.Models;

/// <summary>
/// 直播 APP 电池任务进度。
/// </summary>
public sealed class LiveUserTaskProgress
{
    [JsonPropertyName("is_surplus")]
    public int IsSurplus { get; init; }

    [JsonPropertyName("status")]
    public int Status { get; init; }

    [JsonPropertyName("progress")]
    public int Progress { get; init; }

    [JsonPropertyName("target")]
    public int Target { get; init; }

    [JsonPropertyName("wallet")]
    public LiveUserTaskWallet? Wallet { get; init; }

    [JsonPropertyName("linked_actions_progress")]
    public object? LinkedActionsProgress { get; init; }

    [JsonPropertyName("week_task")]
    public IReadOnlyList<LiveUserWeekTask>? WeekTask { get; init; }

    [JsonPropertyName("week_total")]
    public int WeekTotal { get; init; }

    [JsonPropertyName("week_group")]
    public int WeekGroup { get; init; }

    [JsonPropertyName("day_task")]
    public LiveUserDayTask? DayTask { get; init; }
}

/// <summary>
/// 直播 APP 电池任务钱包信息。
/// </summary>
public sealed class LiveUserTaskWallet
{
    [JsonPropertyName("gold")]
    public long Gold { get; init; }

    [JsonPropertyName("silver")]
    public long Silver { get; init; }
}

/// <summary>
/// 直播 APP 每周电池任务项。
/// </summary>
public sealed class LiveUserWeekTask
{
    [JsonPropertyName("reward_num")]
    public int RewardNum { get; init; }

    [JsonPropertyName("minimal_day")]
    public int MinimalDay { get; init; }

    [JsonPropertyName("status")]
    public int Status { get; init; }

    [JsonPropertyName("id")]
    public int Id { get; init; }
}

/// <summary>
/// 直播 APP 每日电池任务。
/// </summary>
public sealed class LiveUserDayTask
{
    [JsonPropertyName("status")]
    public int Status { get; init; }

    [JsonPropertyName("progress")]
    public int Progress { get; init; }

    [JsonPropertyName("target")]
    public int Target { get; init; }
}

/// <summary>
/// 领取直播 APP 电池任务奖励结果。
/// </summary>
public sealed class LiveUserTaskReceiveRewardsResult
{
    [JsonPropertyName("num")]
    public int Num { get; init; }
}
