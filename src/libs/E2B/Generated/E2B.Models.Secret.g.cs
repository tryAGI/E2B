
#nullable enable

namespace E2B
{
    /// <summary>
    /// Secret metadata. Creates, reads and lists also return the placeholder to callers with write access. The secret value is never returned.
    /// </summary>
    public sealed partial class Secret
    {
        /// <summary>
        /// Identifier of the secret
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("secretID")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SecretID { get; set; }

        /// <summary>
        /// Name of the secret, unique within the project
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Version served to readers that do not name one
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("currentVersion")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long CurrentVersion { get; set; }

        /// <summary>
        /// Customer metadata of the secret. Always present, empty when unset. At most 32 entries; keys are limited to 128 bytes, values to 1024 bytes, and a secret's metadata to 8192 bytes in total.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// Time when the secret was created
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Time when the secret was last updated
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Whether the secret uses a randomized placeholder. Omitted when the mode is unavailable.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("randomizedPlaceholder")]
        public bool? RandomizedPlaceholder { get; set; }

        /// <summary>
        /// String that stands for the secret in sandbox environment variables and in network rule headers. A secret created without randomizedPlaceholder returns its name reference, ${e2b.secrets.&lt;name&gt;}. A secret created with it returns its randomized placeholder, ${e2b.secrets.v2.&lt;random&gt;}, and resolves only through it, never through its name. Treat a randomized placeholder like a credential. Returned on create, list and single-secret reads for callers with write access. A single-secret read omits it when includePlaceholder is false or the backend does not report it. Updates return metadata only.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("placeholder")]
        public string? Placeholder { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Secret" /> class.
        /// </summary>
        /// <param name="secretID">
        /// Identifier of the secret
        /// </param>
        /// <param name="name">
        /// Name of the secret, unique within the project
        /// </param>
        /// <param name="currentVersion">
        /// Version served to readers that do not name one
        /// </param>
        /// <param name="metadata">
        /// Customer metadata of the secret. Always present, empty when unset. At most 32 entries; keys are limited to 128 bytes, values to 1024 bytes, and a secret's metadata to 8192 bytes in total.
        /// </param>
        /// <param name="createdAt">
        /// Time when the secret was created
        /// </param>
        /// <param name="updatedAt">
        /// Time when the secret was last updated
        /// </param>
        /// <param name="randomizedPlaceholder">
        /// Whether the secret uses a randomized placeholder. Omitted when the mode is unavailable.
        /// </param>
        /// <param name="placeholder">
        /// String that stands for the secret in sandbox environment variables and in network rule headers. A secret created without randomizedPlaceholder returns its name reference, ${e2b.secrets.&lt;name&gt;}. A secret created with it returns its randomized placeholder, ${e2b.secrets.v2.&lt;random&gt;}, and resolves only through it, never through its name. Treat a randomized placeholder like a credential. Returned on create, list and single-secret reads for callers with write access. A single-secret read omits it when includePlaceholder is false or the backend does not report it. Updates return metadata only.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Secret(
            string secretID,
            string name,
            long currentVersion,
            global::System.Collections.Generic.Dictionary<string, string> metadata,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            bool? randomizedPlaceholder,
            string? placeholder)
        {
            this.SecretID = secretID ?? throw new global::System.ArgumentNullException(nameof(secretID));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.CurrentVersion = currentVersion;
            this.Metadata = metadata ?? throw new global::System.ArgumentNullException(nameof(metadata));
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.RandomizedPlaceholder = randomizedPlaceholder;
            this.Placeholder = placeholder;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Secret" /> class.
        /// </summary>
        public Secret()
        {
        }

    }
}