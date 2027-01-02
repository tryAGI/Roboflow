#nullable enable

namespace Roboflow
{
    public partial interface IRoboflowClient
    {
        /// <summary>
        /// Depth Estimation with model ID in path<br/>
        /// Run depth estimation. Model ID is specified in the URL path and can contain slashes.
        /// </summary>
        /// <param name="modelId">
        /// Identifier of the model to run
        /// </param>
        /// <param name="countinference"></param>
        /// <param name="serviceSecret"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Roboflow.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Roboflow.DepthEstimationResponse> DepthEstimationWithModelIdInferDepthEstimationModelIdPostAsync(
            string modelId,

            global::Roboflow.DepthEstimationRequest request,
            bool? countinference = default,
            string? serviceSecret = default,
            global::Roboflow.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Depth Estimation with model ID in path<br/>
        /// Run depth estimation. Model ID is specified in the URL path and can contain slashes.
        /// </summary>
        /// <param name="modelId">
        /// Identifier of the model to run
        /// </param>
        /// <param name="countinference"></param>
        /// <param name="serviceSecret"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Roboflow.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Roboflow.AutoSDKHttpResponse<global::Roboflow.DepthEstimationResponse>> DepthEstimationWithModelIdInferDepthEstimationModelIdPostAsResponseAsync(
            string modelId,

            global::Roboflow.DepthEstimationRequest request,
            bool? countinference = default,
            string? serviceSecret = default,
            global::Roboflow.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Depth Estimation with model ID in path<br/>
        /// Run depth estimation. Model ID is specified in the URL path and can contain slashes.
        /// </summary>
        /// <param name="modelId">
        /// Identifier of the model to run
        /// </param>
        /// <param name="countinference"></param>
        /// <param name="serviceSecret"></param>
        /// <param name="id"></param>
        /// <param name="apiKey">
        /// Roboflow API Key that will be passed to the model during initialization for artifact retrieval
        /// </param>
        /// <param name="usageBillable">
        /// Default Value: true
        /// </param>
        /// <param name="start"></param>
        /// <param name="source"></param>
        /// <param name="sourceInfo"></param>
        /// <param name="streamPipelineContextId">
        /// Internal stream-pipeline frame pairing id. Not part of the public API.
        /// </param>
        /// <param name="disableModelMonitoring">
        /// If true, disables model monitoring for this request<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestModelId"></param>
        /// <param name="modelType">
        /// The type of the model, usually referring to what task the model performs
        /// </param>
        /// <param name="image"></param>
        /// <param name="depthVersionId">
        /// The version ID of the depth estimation model<br/>
        /// Default Value: small
        /// </param>
        /// <param name="depthMapFormat">
        /// Serialization format for `normalized_depth` in the response: `json` (default, wire-compatible with older clients) returns the nested float list; `png16` returns a base64 16-bit grayscale PNG (quantization step 1/65535, typically &gt;10x smaller payload - `inference_sdk` decodes it back to a numpy array when requested via `depth_map_format='png16'`); `png8` returns a base64 8-bit grayscale PNG (256 depth levels, roughly another order of magnitude smaller - fine for visualization/thresholding, lossy for geometric use).<br/>
        /// Default Value: json
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Roboflow.DepthEstimationResponse> DepthEstimationWithModelIdInferDepthEstimationModelIdPostAsync(
            string modelId,
            string id,
            global::Roboflow.AnyOf<global::System.Collections.Generic.IList<global::Roboflow.InferenceRequestImage>, global::Roboflow.InferenceRequestImage> image,
            bool? countinference = default,
            string? serviceSecret = default,
            string? apiKey = default,
            bool? usageBillable = default,
            double? start = default,
            string? source = default,
            string? sourceInfo = default,
            string? streamPipelineContextId = default,
            bool? disableModelMonitoring = default,
            string? requestModelId = default,
            string? modelType = default,
            string? depthVersionId = default,
            global::Roboflow.DepthEstimationRequestDepthMapFormat? depthMapFormat = default,
            global::Roboflow.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}