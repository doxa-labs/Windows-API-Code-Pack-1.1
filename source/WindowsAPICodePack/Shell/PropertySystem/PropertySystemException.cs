using System;
using System.Runtime.InteropServices;

namespace Microsoft.WindowsAPICodePack.Shell.PropertySystem
{
    /// <summary>An exception thrown when an error occurs while dealing with the Property System API.</summary>
    [Serializable]
    public class PropertySystemException : ExternalException
    {
        /// <summary>Default constructor.</summary>
        public PropertySystemException() { }

        /// <summary>Initializes an excpetion with a custom message.</summary>
        /// <param name="message"></param>
        public PropertySystemException(string message) : base(message) { }

        /// <summary>Initializes an exception with custom message and inner exception.</summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public PropertySystemException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>Initializes an exception with custom message and error code.</summary>
        /// <param name="message"></param>
        /// <param name="errorCode"></param>
        public PropertySystemException(string message, int errorCode) : base(message, errorCode) { }

        /// <summary>Initializes an exception from serialization info and a context.</summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
#if NET8_0_OR_GREATER
        [System.Obsolete("This API supports obsolete formatter-based serialization. It should not be called or extended by application code.", DiagnosticId = "SYSLIB0051", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
#endif
        protected PropertySystemException(
            System.Runtime.Serialization.SerializationInfo info,
            System.Runtime.Serialization.StreamingContext context)
            : base(info, context)
        {
        }
    }
}