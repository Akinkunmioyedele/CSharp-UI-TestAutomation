using System;
using NUnit.Framework;

namespace DemoBlazeUIAutomation
{
    public static class EnvironmentData
    {
        public static string baseUrl { get; } = TestContext.Parameters["baseUrl"] ?? "baseUrl";
        public static string browser { get; } = TestContext.Parameters["browser"] ?? "browser";

    }
}
