#nullable enable

namespace Roboflow
{
    public partial interface IRoboflowClient
    {
        /// <summary>
        /// SAM3 PCS (promptable concept segmentation)<br/>
        /// Run the SAM3 PCS (promptable concept segmentation) to generate segmentations for image data.
        /// </summary>
        /// <param name="countinference"></param>
        /// <param name="serviceSecret"></param>
        /// <param name="source">
        /// The source of the inference request
        /// </param>
        /// <param name="sourceInfo">
        /// The detailed source information of the inference request
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Roboflow.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Roboflow.Sam3SegmentationResponse> Sam3ConceptSegmentSam3ConceptSegmentPostAsync(

            global::Roboflow.Sam3SegmentationRequest request,
            bool? countinference = default,
            string? serviceSecret = default,
            string? source = default,
            string? sourceInfo = default,
            global::Roboflow.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// SAM3 PCS (promptable concept segmentation)<br/>
        /// Run the SAM3 PCS (promptable concept segmentation) to generate segmentations for image data.
        /// </summary>
        /// <param name="countinference"></param>
        /// <param name="serviceSecret"></param>
        /// <param name="source">
        /// The source of the inference request
        /// </param>
        /// <param name="sourceInfo">
        /// The detailed source information of the inference request
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Roboflow.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Roboflow.AutoSDKHttpResponse<global::Roboflow.Sam3SegmentationResponse>> Sam3ConceptSegmentSam3ConceptSegmentPostAsResponseAsync(

            global::Roboflow.Sam3SegmentationRequest request,
            bool? countinference = default,
            string? serviceSecret = default,
            string? source = default,
            string? sourceInfo = default,
            global::Roboflow.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// SAM3 PCS (promptable concept segmentation)<br/>
        /// Run the SAM3 PCS (promptable concept segmentation) to generate segmentations for image data.
        /// </summary>
        /// <param name="countinference"></param>
        /// <param name="serviceSecret"></param>
        /// <param name="source">
        /// The source of the inference request
        /// </param>
        /// <param name="sourceInfo">
        /// The detailed source information of the inference request
        /// </param>
        /// <param name="id"></param>
        /// <param name="apiKey">
        /// Roboflow API Key that will be passed to the model during initialization for artifact retrieval
        /// </param>
        /// <param name="usageBillable">
        /// Default Value: true
        /// </param>
        /// <param name="start"></param>
        /// <param name="requestSource"></param>
        /// <param name="requestSourceInfo"></param>
        /// <param name="streamPipelineContextId">
        /// Internal stream-pipeline frame pairing id. Not part of the public API.
        /// </param>
        /// <param name="disableModelMonitoring">
        /// If true, disables model monitoring for this request<br/>
        /// Default Value: false
        /// </param>
        /// <param name="modelId">
        /// The model ID of SAM3. Use 'sam3/sam3_final' to target the generic base model.<br/>
        /// Default Value: sam3/sam3_final
        /// </param>
        /// <param name="format">
        /// One of 'polygon', 'rle'<br/>
        /// Default Value: polygon
        /// </param>
        /// <param name="image">
        /// The image to be segmented.
        /// </param>
        /// <param name="imageId">
        /// Optional ID for caching embeddings.
        /// </param>
        /// <param name="outputProbThresh">
        /// Score threshold for outputs.<br/>
        /// Default Value: 0.5F
        /// </param>
        /// <param name="prompts">
        /// List of prompts (text and/or visual)
        /// </param>
        /// <param name="nmsIouThreshold">
        /// IoU threshold for cross-prompt NMS. If None, NMS is disabled. Must be in [0.0, 1.0] when set.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Roboflow.Sam3SegmentationResponse> Sam3ConceptSegmentSam3ConceptSegmentPostAsync(
            string id,
            global::Roboflow.InferenceRequestImage image,
            global::System.Collections.Generic.IList<global::Roboflow.Sam3Prompt> prompts,
            bool? countinference = default,
            string? serviceSecret = default,
            string? source = default,
            string? sourceInfo = default,
            string? apiKey = default,
            bool? usageBillable = default,
            double? start = default,
            string? requestSource = default,
            string? requestSourceInfo = default,
            string? streamPipelineContextId = default,
            bool? disableModelMonitoring = default,
            string? modelId = default,
            string? format = default,
            string? imageId = default,
            double? outputProbThresh = default,
            double? nmsIouThreshold = default,
            global::Roboflow.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}