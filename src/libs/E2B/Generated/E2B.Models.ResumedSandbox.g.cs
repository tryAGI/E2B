
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace E2B
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResumedSandbox
    {
        /// <summary>
        /// Time to live for the sandbox in seconds.<br/>
        /// Default Value: 15
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeout")]
        public int? Timeout { get; set; }

        /// <summary>
        /// Online vCPU target for the resumed sandbox. Defaults to the snapshot's cpuCount; at most the template's maxCpuCount (fixed-size templates accept only their cpuCount).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cpuCount")]
        public int? CpuCount { get; set; }

        /// <summary>
        /// Memory for the resumed sandbox in MiB. Defaults to the memory the sandbox had when it was paused; at most the template's maxMemoryMB, in steps of 128 MiB above its memoryMB. A size below the one the sandbox paused with, down to the template's memoryMB, is accepted only where resuming with less memory is enabled, and is refused with 400 elsewhere. It is best effort: the sandbox may keep more memory than asked for, never less, and the response's memoryMB reports the size it kept.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memoryMB")]
        public int? MemoryMB { get; set; }

        /// <summary>
        /// Automatically pauses the sandbox after the timeout
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("autoPause")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public bool? AutoPause { get; set; }

        /// <summary>
        /// Defaults to true. When false, resume from disk state only: the sandbox cold-boots fresh and any memory in the snapshot is ignored, never modified or deleted. Disk state has crash-recovery semantics — writes not flushed before the pause may be lost. A no-op for snapshots that contain no memory. Rejected with an error in environments where this capability is not enabled, never silently downgraded to a memory restore. A snapshot taken while the sandbox guest agent was not responding (envdUnresponsiveAtPause) can only be resumed this way, and needs no enablement.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memory")]
        public bool? Memory { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResumedSandbox" /> class.
        /// </summary>
        /// <param name="timeout">
        /// Time to live for the sandbox in seconds.<br/>
        /// Default Value: 15
        /// </param>
        /// <param name="cpuCount">
        /// Online vCPU target for the resumed sandbox. Defaults to the snapshot's cpuCount; at most the template's maxCpuCount (fixed-size templates accept only their cpuCount).
        /// </param>
        /// <param name="memoryMB">
        /// Memory for the resumed sandbox in MiB. Defaults to the memory the sandbox had when it was paused; at most the template's maxMemoryMB, in steps of 128 MiB above its memoryMB. A size below the one the sandbox paused with, down to the template's memoryMB, is accepted only where resuming with less memory is enabled, and is refused with 400 elsewhere. It is best effort: the sandbox may keep more memory than asked for, never less, and the response's memoryMB reports the size it kept.
        /// </param>
        /// <param name="memory">
        /// Defaults to true. When false, resume from disk state only: the sandbox cold-boots fresh and any memory in the snapshot is ignored, never modified or deleted. Disk state has crash-recovery semantics — writes not flushed before the pause may be lost. A no-op for snapshots that contain no memory. Rejected with an error in environments where this capability is not enabled, never silently downgraded to a memory restore. A snapshot taken while the sandbox guest agent was not responding (envdUnresponsiveAtPause) can only be resumed this way, and needs no enablement.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResumedSandbox(
            int? timeout,
            int? cpuCount,
            int? memoryMB,
            bool? memory)
        {
            this.Timeout = timeout;
            this.CpuCount = cpuCount;
            this.MemoryMB = memoryMB;
            this.Memory = memory;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResumedSandbox" /> class.
        /// </summary>
        public ResumedSandbox()
        {
        }

    }
}