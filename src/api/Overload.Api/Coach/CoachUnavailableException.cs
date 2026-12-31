namespace Overload.Api.Coach;

/// <summary>The coach got no usable answer from an AI service. It is never the same as an answer without insights.</summary>
public class CoachUnavailableException(string message, Exception? innerException = null)
    : Exception(message, innerException);
