namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public record Success(double Time, string? ErrorMessage = null)
{
    public bool IsSuccess => ErrorMessage == null;
    public bool IsFailure => ErrorMessage != null;
}