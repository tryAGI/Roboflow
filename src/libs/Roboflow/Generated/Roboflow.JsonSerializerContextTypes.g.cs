
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Roboflow
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.ActionRecognitionInferenceRequest? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.InferenceRequestVideo? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<double?, global::Roboflow.ActionRecognitionInferenceRequestConfidence?>? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.ActionRecognitionInferenceRequestConfidence? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.ActionRecognitionInferenceResponse? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.ResolvedModel? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Roboflow.ActionRecognitionPrediction>? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.ActionRecognitionPrediction? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.ActionRecognitionInferenceResponseSpanSemantics? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.Box? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.BoxXYXY? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.ClipCompareRequest? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::Roboflow.InferenceRequestImage, string>? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.InferenceRequestImage? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::System.Collections.Generic.IList<global::Roboflow.InferenceRequestImage>, global::Roboflow.InferenceRequestImage, string, global::System.Collections.Generic.IList<string>, object>? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Roboflow.InferenceRequestImage>? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.ClipCompareResponse? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::System.Collections.Generic.IList<double>, global::System.Collections.Generic.Dictionary<string, double>>? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<double>? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, double>? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.ClipEmbeddingResponse? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<double>>? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.ClipImageEmbeddingRequest? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::System.Collections.Generic.IList<global::Roboflow.InferenceRequestImage>, global::Roboflow.InferenceRequestImage>? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.ClipTextEmbeddingRequest? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::System.Collections.Generic.IList<string>, string>? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.DepthEstimationRequest? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.DepthEstimationRequestDepthMapFormat? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.DepthEstimationResponse? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<string, global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<double>>>? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.DepthEstimationResponseDepthMapFormat? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.DoctrOCRInferenceRequest? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.EasyOCRInferenceRequest? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.EmbeddingInfo? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.EmbeddingInfoOutputType? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.GroundingDINOInferenceRequest? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.HTTPValidationError? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Roboflow.ValidationError>? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.ValidationError? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.ImageEmbeddingRequest? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.ImageEmbeddingRequestOutputType? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.ImageEmbeddingResponse? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.InferenceResponseImage? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.LMMInferenceRequest? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.LMMInferenceResponse? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::System.Collections.Generic.IList<global::Roboflow.InferenceResponseImage>, global::Roboflow.InferenceResponseImage>? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Roboflow.InferenceResponseImage>? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<string, object>? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.ModelDescriptionEntity? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.ModelsDescriptions? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Roboflow.ModelDescriptionEntity>? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.OCRInferenceResponse? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Roboflow.ObjectDetectionPrediction>? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.ObjectDetectionPrediction? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.ObjectDetectionInferenceResponse? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.OwlV2InferenceRequest? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Roboflow.TrainingImage>? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.TrainingImage? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.OwlV2TextInferenceRequest? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.PPOCRInferenceRequest? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.PerceptionEncoderCompareRequest? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.PerceptionEncoderCompareResponse? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.PerceptionEncoderEmbeddingResponse? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.PerceptionEncoderImageEmbeddingRequest? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.PerceptionEncoderTextEmbeddingRequest? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.Point? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.Sam2EmbeddingRequest? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.Sam2EmbeddingResponse? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.Sam2Prompt? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Roboflow.Point>? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.Sam2PromptSet? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Roboflow.Sam2Prompt>? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.Sam2SegmentationPrediction? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<int>>>, object>? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<int>>>? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<int>>? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<int>? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.Sam2SegmentationRequest? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.Sam2SegmentationResponse? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Roboflow.Sam2SegmentationPrediction>? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.Sam3EmbeddingResponse? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.Sam3Prompt? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Roboflow.AnyOf<global::Roboflow.Box, global::Roboflow.BoxXYXY>>? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::Roboflow.Box, global::Roboflow.BoxXYXY>? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Roboflow.AnyOf<int?, bool?>>? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<int?, bool?>? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.Sam3PromptEcho? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.Sam3PromptResult? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Roboflow.Sam3SegmentationPrediction>? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.Sam3SegmentationPrediction? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.Sam3SegmentationRequest? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Roboflow.Sam3Prompt>? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.Sam3SegmentationResponse? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Roboflow.Sam3PromptResult>? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.SamEmbeddingRequest? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.SamEmbeddingResponse? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<double>>>>, object>? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<double>>>>? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<double>>>? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.SamSegmentationRequest? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<double>>>, object>? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.SamSegmentationResponse? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.ServerVersionInfo? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.StubResponse? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.TrOCRInferenceRequest? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.TrainBox? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Roboflow.TrainBox>? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Roboflow.AnyOf<string, int?>>? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<string, int?>? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.YOLOWorldInferenceRequest? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::Roboflow.OwlV2InferenceRequest, global::Roboflow.OwlV2TextInferenceRequest>? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<double?, global::Roboflow.LegacyInferFromRequestDatasetIdVersionIdPostConfidence2?>? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.LegacyInferFromRequestDatasetIdVersionIdPostConfidence2? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.LegacyInferFromRequestDatasetIdVersionIdPostResponseMaskFormat? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<double?, global::Roboflow.LegacyInferFromRequestDatasetIdVersionIdGetConfidence2?>? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.LegacyInferFromRequestDatasetIdVersionIdGetConfidence2? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.LegacyInferFromRequestDatasetIdVersionIdGetResponseMaskFormat? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Roboflow.LMMInferenceResponse>? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Roboflow.ObjectDetectionInferenceResponse>? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::Roboflow.OCRInferenceResponse, global::System.Collections.Generic.IList<global::Roboflow.OCRInferenceResponse>>? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Roboflow.OCRInferenceResponse>? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::Roboflow.ObjectDetectionInferenceResponse, global::System.Collections.Generic.IList<global::Roboflow.ObjectDetectionInferenceResponse>>? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::Roboflow.ActionRecognitionInferenceResponse, global::Roboflow.StubResponse>? Type129 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Roboflow.ActionRecognitionPrediction>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::System.Collections.Generic.List<global::Roboflow.InferenceRequestImage>, global::Roboflow.InferenceRequestImage, string, global::System.Collections.Generic.List<string>, object>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Roboflow.InferenceRequestImage>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::System.Collections.Generic.List<double>, global::System.Collections.Generic.Dictionary<string, double>>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<double>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.List<double>>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::System.Collections.Generic.List<global::Roboflow.InferenceRequestImage>, global::Roboflow.InferenceRequestImage>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::System.Collections.Generic.List<string>, string>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<string, global::System.Collections.Generic.List<global::System.Collections.Generic.List<double>>>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Roboflow.ValidationError>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::System.Collections.Generic.List<global::Roboflow.InferenceResponseImage>, global::Roboflow.InferenceResponseImage>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Roboflow.InferenceResponseImage>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Roboflow.ModelDescriptionEntity>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Roboflow.ObjectDetectionPrediction>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Roboflow.TrainingImage>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Roboflow.Point>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Roboflow.Sam2Prompt>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>>>, object>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>>>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<int>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Roboflow.Sam2SegmentationPrediction>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Roboflow.AnyOf<global::Roboflow.Box, global::Roboflow.BoxXYXY>>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Roboflow.AnyOf<int?, bool?>>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Roboflow.Sam3SegmentationPrediction>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Roboflow.Sam3Prompt>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Roboflow.Sam3PromptResult>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::System.Collections.Generic.List<double>>>>, object>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::System.Collections.Generic.List<double>>>>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::System.Collections.Generic.List<double>>>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::System.Collections.Generic.List<double>>>, object>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Roboflow.TrainBox>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Roboflow.AnyOf<string, int?>>? ListType33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Roboflow.LMMInferenceResponse>? ListType34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Roboflow.ObjectDetectionInferenceResponse>? ListType35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::Roboflow.OCRInferenceResponse, global::System.Collections.Generic.List<global::Roboflow.OCRInferenceResponse>>? ListType36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Roboflow.OCRInferenceResponse>? ListType37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Roboflow.AnyOf<global::Roboflow.ObjectDetectionInferenceResponse, global::System.Collections.Generic.List<global::Roboflow.ObjectDetectionInferenceResponse>>? ListType38 { get; set; }
    }
}