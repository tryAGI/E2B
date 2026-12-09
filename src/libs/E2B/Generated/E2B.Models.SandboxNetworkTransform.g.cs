
#nullable enable

namespace E2B
{
    /// <summary>
    /// Transformations applied to matching egress requests before forwarding.
    /// </summary>
    public sealed partial class SandboxNetworkTransform
    {
        /// <summary>
        /// HTTP headers to inject or override in matching requests. An existing header with the same name is replaced. A value may contain secret placeholders, which the egress proxy resolves when it forwards the request. A value that contains a randomized placeholder (${e2b.secrets.v2.&lt;random&gt;}) is applied only to a request that sends this header with exactly the configured value, and the header is removed from any other request. The API trims spaces and tabs from the ends of the configured value before matching. The value must not reference a workload identity token, and its header name must not repeat in the domain's rules in any letter case. The API stores the complete value and sends it to the sandbox's node, which compares it with the header of the request. Sandbox details omit the header.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("headers")]
        public global::System.Collections.Generic.Dictionary<string, string>? Headers { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxNetworkTransform" /> class.
        /// </summary>
        /// <param name="headers">
        /// HTTP headers to inject or override in matching requests. An existing header with the same name is replaced. A value may contain secret placeholders, which the egress proxy resolves when it forwards the request. A value that contains a randomized placeholder (${e2b.secrets.v2.&lt;random&gt;}) is applied only to a request that sends this header with exactly the configured value, and the header is removed from any other request. The API trims spaces and tabs from the ends of the configured value before matching. The value must not reference a workload identity token, and its header name must not repeat in the domain's rules in any letter case. The API stores the complete value and sends it to the sandbox's node, which compares it with the header of the request. Sandbox details omit the header.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxNetworkTransform(
            global::System.Collections.Generic.Dictionary<string, string>? headers)
        {
            this.Headers = headers;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxNetworkTransform" /> class.
        /// </summary>
        public SandboxNetworkTransform()
        {
        }

    }
}