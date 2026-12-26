#nullable enable

namespace Roboflow
{
    public partial interface IRoboflowClient
    {
        /// <summary>
        /// V2 Model Interface<br/>
        /// Discover model interface — supported actions, params, output schemas.<br/>
        /// Resolution order:<br/>
        ///   1. Ask the proxy for the loaded-model interface. Cheap, in-memory.<br/>
        ///   2. Resolve the task_type via the Roboflow registry (TTL-cached), the<br/>
        ///      lookup HTTP dispatch uses. Only actions with a v2 HTTP handler for<br/>
        ///      it are advertised: a loaded model reports their runtime specs, an<br/>
        ///      unloaded one the static handler interface — no load required.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Roboflow.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> V2ModelInterfaceV2ModelsInterfaceGetAsync(
            global::Roboflow.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// V2 Model Interface<br/>
        /// Discover model interface — supported actions, params, output schemas.<br/>
        /// Resolution order:<br/>
        ///   1. Ask the proxy for the loaded-model interface. Cheap, in-memory.<br/>
        ///   2. Resolve the task_type via the Roboflow registry (TTL-cached), the<br/>
        ///      lookup HTTP dispatch uses. Only actions with a v2 HTTP handler for<br/>
        ///      it are advertised: a loaded model reports their runtime specs, an<br/>
        ///      unloaded one the static handler interface — no load required.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Roboflow.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Roboflow.AutoSDKHttpResponse<string>> V2ModelInterfaceV2ModelsInterfaceGetAsResponseAsync(
            global::Roboflow.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}