#nullable enable

namespace E2B
{
    public partial interface ISecretsClient
    {
        /// <summary>
        /// Get a secret<br/>
        /// Get one secret by ID or name. A caller with write access also receives the placeholder unless includePlaceholder is false. A read-only caller receives metadata only.
        /// </summary>
        /// <param name="secretID">
        /// Identifier of the secret (sec_ prefixed), or its canonical lower-case name
        /// </param>
        /// <param name="includePlaceholder"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::E2B.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::E2B.Secret> GetSecretsBySecretIDAsync(
            string secretID,
            bool? includePlaceholder = default,
            global::E2B.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a secret<br/>
        /// Get one secret by ID or name. A caller with write access also receives the placeholder unless includePlaceholder is false. A read-only caller receives metadata only.
        /// </summary>
        /// <param name="secretID">
        /// Identifier of the secret (sec_ prefixed), or its canonical lower-case name
        /// </param>
        /// <param name="includePlaceholder"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::E2B.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::E2B.AutoSDKHttpResponse<global::E2B.Secret>> GetSecretsBySecretIDAsResponseAsync(
            string secretID,
            bool? includePlaceholder = default,
            global::E2B.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}