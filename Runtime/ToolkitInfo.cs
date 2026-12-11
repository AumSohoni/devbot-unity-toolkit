namespace DevToolkit
{
    /// <summary>
    /// Build metadata for the runtime assembly. Kept trivial on purpose:
    /// it proves the package compiles and gives tests something stable to assert on.
    /// </summary>
    public static class ToolkitInfo
    {
        /// <summary>Semantic version of this package.</summary>
        public const string Version = "0.1.0";

        /// <summary>Assembly name, useful in diagnostics.</summary>
        public const string AssemblyName = "DevToolkit.Runtime";
    }
}
