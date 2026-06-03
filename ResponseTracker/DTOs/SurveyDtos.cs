using ResponseTracker.Domain.Entities;

namespace ResponseTracker.DTOs;

public record CreateSurveyDto(string Title, string? Description);

public record UpdateSurveyDto(string Title, string? Description, bool IsActive);

public record SurveyDto(int Id, string Title, string? Description, DateTime CreatedAt, bool IsActive, List<QuestionDto> Questions);

public record CreateQuestionDto(string Text, QuestionType Type, int Order, bool IsRequired, List<CreateOptionDto> Options);

public record QuestionDto(int Id, string Text, QuestionType Type, int Order, bool IsRequired, List<OptionDto> Options);

public record CreateOptionDto(string Text, int Order);

public record OptionDto(int Id, string Text, int Order);

public record SubmitResponseDto(string? RespondentName, List<SubmitAnswerDto> Answers);

public record SubmitAnswerDto(int QuestionId, int? OptionId, string? TextValue);

public record ResponseDto(int Id, string? RespondentName, DateTime SubmittedAt, List<AnswerDto> Answers);

public record AnswerDto(int QuestionId, int? OptionId, string? TextValue);

public record SurveyResultDto(int SurveyId, string Title, int TotalResponses, List<QuestionResultDto> Questions);

public record QuestionResultDto(int QuestionId, string Text, List<OptionResultDto> Options, int TextAnswerCount);

public record OptionResultDto(int OptionId, string Text, int Count, double Percentage);

// Invitation DTOs
public record CreateInvitationDto(
    string PhoneNumber,
    string? CustomerName,
    string? PurchaseInfo,
    int SurveyId,
    int? ExpiresInDays);

public record InvitationDto(
    int Id,
    string PhoneNumber,
    string? CustomerName,
    string? PurchaseInfo,
    string SurveyTitle,
    string Token,
    string SurveyLink,
    DateTime CreatedAt,
    DateTime? ExpiresAt,
    bool IsUsed);

// Public survey view (for customer via token)
public record PublicSurveyDto(
    string Title,
    string? Description,
    string? CustomerName,
    string? PurchaseInfo,
    List<QuestionDto> Questions);
