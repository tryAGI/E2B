
#nullable enable

namespace E2B
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BuildInfo
    {
        /// <summary>
        /// Template names related to this build, if available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("names")]
        public global::System.Collections.Generic.IList<string>? Names { get; set; }

        /// <summary>
        /// Build creation timestamp in RFC3339 format.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Build completion timestamp in RFC3339 format, if finished.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("finishedAt")]
        public global::System.DateTime? FinishedAt { get; set; }

        /// <summary>
        /// Build status as the builds list reports it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::E2B.JsonConverters.BuildStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::E2B.BuildStatus Status { get; set; }

        /// <summary>
        /// Failure message when status is `failed`, otherwise `null`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("statusMessage")]
        public string? StatusMessage { get; set; }

        /// <summary>
        /// CPU cores configured for the build.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cpuCount")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long CpuCount { get; set; }

        /// <summary>
        /// Maximum CPU count for resizable templates; absent for fixed-size builds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxCpuCount")]
        public long? MaxCpuCount { get; set; }

        /// <summary>
        /// Memory in MiB a sandbox created from this build starts with: the build's memory, or for a snapshot of a grown sandbox the size it was taken at.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memoryMB")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long MemoryMB { get; set; }

        /// <summary>
        /// Memory sandboxes of this build can grow to, in MiB; absent for builds whose memory cannot grow.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxMemoryMB")]
        public long? MaxMemoryMB { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildInfo" /> class.
        /// </summary>
        /// <param name="createdAt">
        /// Build creation timestamp in RFC3339 format.
        /// </param>
        /// <param name="status">
        /// Build status as the builds list reports it.
        /// </param>
        /// <param name="cpuCount">
        /// CPU cores configured for the build.
        /// </param>
        /// <param name="memoryMB">
        /// Memory in MiB a sandbox created from this build starts with: the build's memory, or for a snapshot of a grown sandbox the size it was taken at.
        /// </param>
        /// <param name="names">
        /// Template names related to this build, if available.
        /// </param>
        /// <param name="finishedAt">
        /// Build completion timestamp in RFC3339 format, if finished.
        /// </param>
        /// <param name="statusMessage">
        /// Failure message when status is `failed`, otherwise `null`.
        /// </param>
        /// <param name="maxCpuCount">
        /// Maximum CPU count for resizable templates; absent for fixed-size builds.
        /// </param>
        /// <param name="maxMemoryMB">
        /// Memory sandboxes of this build can grow to, in MiB; absent for builds whose memory cannot grow.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BuildInfo(
            global::System.DateTime createdAt,
            global::E2B.BuildStatus status,
            long cpuCount,
            long memoryMB,
            global::System.Collections.Generic.IList<string>? names,
            global::System.DateTime? finishedAt,
            string? statusMessage,
            long? maxCpuCount,
            long? maxMemoryMB)
        {
            this.Names = names;
            this.CreatedAt = createdAt;
            this.FinishedAt = finishedAt;
            this.Status = status;
            this.StatusMessage = statusMessage;
            this.CpuCount = cpuCount;
            this.MaxCpuCount = maxCpuCount;
            this.MemoryMB = memoryMB;
            this.MaxMemoryMB = maxMemoryMB;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildInfo" /> class.
        /// </summary>
        public BuildInfo()
        {
        }

    }
}