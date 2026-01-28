using InterviewAtlas.Domain.Enums;

namespace InterviewAtlas.Application.InterviewLogs;

public sealed record InterviewQuestionDto(
    Guid Id,
    string QuestionText,
    QuestionCategory Category,
    QuestionDifficulty? Difficulty,
    string? Notes);

public sealed record InterviewLogDetailDto(
    Guid Id,
    Guid ClientId,
    Guid ClientUnitId,
    string CreatedByUserId,
    DateOnly InterviewDate,
    CandidateLevel CandidateLevel,
    InterviewOutcome Outcome,
    string? ReactionNotes,
    string? OverallNotes,
    bool IsInterviewerAnonymous,
    IReadOnlyList<InterviewQuestionDto> Questions);

public sealed record CreateInterviewQuestionRequest(
    Guid? Id,
    string QuestionText,
    QuestionCategory Category,
    QuestionDifficulty? Difficulty,
    string? Notes);

public sealed record CreateInterviewLogRequest(
    Guid ClientId,
    Guid ClientUnitId,
    DateOnly InterviewDate,
    CandidateLevel CandidateLevel,
    InterviewOutcome Outcome,
    string? ReactionNotes,
    string? OverallNotes,
    bool IsInterviewerAnonymous,
    IReadOnlyList<CreateInterviewQuestionRequest> Questions);

public sealed record UpdateInterviewLogRequest(
    Guid ClientId,
    Guid ClientUnitId,
    DateOnly InterviewDate,
    CandidateLevel CandidateLevel,
    InterviewOutcome Outcome,
    string? ReactionNotes,
    string? OverallNotes,
    bool IsInterviewerAnonymous,
    IReadOnlyList<CreateInterviewQuestionRequest> Questions);

public sealed record InterviewLogSearchRequest(
    Guid? ClientId,
    Guid? ClientUnitId,
    QuestionCategory? Category,
    CandidateLevel? CandidateLevel,
    InterviewOutcome? Outcome,
    DateOnly? From,
    DateOnly? To,
    string? Keyword,
    int Page = 1,
    int PageSize = 20);

public sealed record InterviewLogSearchItemDto(
    Guid Id,
    Guid ClientId,
    Guid ClientUnitId,
    DateOnly InterviewDate,
    CandidateLevel CandidateLevel,
    InterviewOutcome Outcome,
    string? Snippet);