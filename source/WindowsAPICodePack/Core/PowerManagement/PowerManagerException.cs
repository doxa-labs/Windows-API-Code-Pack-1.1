using System;

namespace Microsoft.WindowsAPICodePack.ApplicationServices
{
    /// <summary>This exception is thrown when there are problems with getting piece of data within PowerManager.</summary>
    [Serializable]
    public class PowerManagerException : Exception
    {
        /// <summary>Default constructor.</summary>
        public PowerManagerException() { }

        /// <summary>Initializes an excpetion with a custom message.</summary>
        /// <param name="message">A custom message for the exception.</param>
        public PowerManagerException(string message) : base(message) { }

        /// <summary>Initializes an exception with custom message and inner exception.</summary>
        /// <param name="message">A custom message for the exception.</param>
        /// <param name="innerException">An inner exception on which to base this exception.</param>
        public PowerManagerException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>Initializes an exception from serialization info and a context.</summary>
        /// <param name="info">SerializationInfo for the exception.</param>
        /// <param name="context">StreamingContext for the exception.</param>
#if NET8_0_OR_GREATER
        [System.Obsolete("This API supports obsolete formatter-based serialization. It should not be called or extended by application code.", DiagnosticId = "SYSLIB0051", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
#endif
        protected PowerManagerException(
            System.Runtime.Serialization.SerializationInfo info,
            System.Runtime.Serialization.StreamingContext context)
            : base(info, context)
        {
        }
    }
}