using System;

namespace Ytg.Framework.Exceptions;

/// <summary>
/// This is a "catch all" exception in the framework for
/// use when there is no specific exception.  This allows us to wrap all system exceptions
/// with one of our exceptions in order to hide details.
/// </summary>
/// <remarks>2014-01-18 - Tim Yocum</remarks>
public sealed class UnexpectedException : Exception
{
    /// <summary>
    /// The message of the unexpected exception
    /// </summary>
    public string ErrorMessage { get; set; }

    /// <summary>
    /// The constructor for this exception
    /// </summary>
    /// <param name="errorMessage">the error code to raise</param>
    /// <param name="args">any additional arguments for the error message</param>
    public UnexpectedException(string errorMessage,
                               params object[] args)
    {
        ErrorMessage = string.Format(errorMessage, args);
    }
}