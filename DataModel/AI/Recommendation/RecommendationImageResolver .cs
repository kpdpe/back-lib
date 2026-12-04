using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.AI.Model;
using ScanPay.Utility.Model;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public sealed class RecommendationImageResolver :
        IRecommendationImageResolver
    {
        public async Task<RecommendationImageResolution>
            WaitForGeneratedImageAsync(
                string recommendationID,
                ILambdaContext lambdaContext,
                TimeSpan timeout,
                TimeSpan pollInterval,
                CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(
                recommendationID))
            {
                return new RecommendationImageResolution
                {
                    RecommendationID =
                        recommendationID ?? string.Empty,

                    WasRequested =
                        false,

                    Error =
                        "Recommendation ID is required."
                };
            }

            ArgumentNullException.ThrowIfNull(
                lambdaContext);

            if (timeout <= TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(timeout));
            }

            if (pollInterval <= TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(pollInterval));
            }

            var normalizedRecommendationID =
                recommendationID.Trim();

            var startedAt =
                DateTime.UtcNow;

            var deadline =
                startedAt.Add(
                    timeout);

            var lastStatus =
                string.Empty;

            while (DateTime.UtcNow < deadline)
            {
                cancellationToken
                    .ThrowIfCancellationRequested();

                var recommendationDb =
                    await DbCRUD<AIRecommendationDb>
                        .ReadAsync(
                            normalizedRecommendationID,
                            lambdaContext);

                if (recommendationDb == null)
                {
                    Logger.LogLine(
                        $"Recommendation was not found while " +
                        $"waiting for its image. " +
                        $"RecommendationID=" +
                        $"{normalizedRecommendationID}",
                        lambdaContext);

                    return new RecommendationImageResolution
                    {
                        RecommendationID =
                            normalizedRecommendationID,

                        WasRequested =
                            false,

                        Error =
                            "Recommendation was not found."
                    };
                }

                AIRecommendationResult? recommendation =
                    null;

                if (FormatValue.NotEmptyValue(
                    recommendationDb.ResultJson))
                {
                    try
                    {
                        recommendation =
                            JsonConvert.DeserializeObject<
                                AIRecommendationResult>(
                                    recommendationDb.ResultJson);
                    }
                    catch (JsonException ex)
                    {
                        Logger.LogLine(
                            $"Recommendation result JSON is invalid. " +
                            $"RecommendationID=" +
                            $"{normalizedRecommendationID}, " +
                            $"Error={ex.Message}",
                            lambdaContext);
                    }
                }

                if (recommendation == null)
                {
                    Logger.LogLine(
                        $"Recommendation result is unavailable while " +
                        $"waiting for its image. " +
                        $"RecommendationID=" +
                        $"{normalizedRecommendationID}, " +
                        $"RecommendationStatus=" +
                        $"{recommendationDb.Status}",
                        lambdaContext);

                    lastStatus =
                        NormalizeValue(
                            recommendationDb.Status);

                    await DelayUntilNextPollAsync(
                        pollInterval,
                        deadline,
                        cancellationToken);

                    continue;
                }

                var imageStatus =
                    NormalizeValue(
                        recommendation.ImageStatus);

                lastStatus =
                    imageStatus;

                var generatedImage =
                    recommendation
                        .Images?
                        .FirstOrDefault(
                            HasGeneratedImage);

                if (generatedImage != null)
                {
                    generatedImage =
                        NormalizeImage(
                            generatedImage);

                    Logger.LogLine(
                        $"Recommendation image is ready. " +
                        $"RecommendationID=" +
                        $"{normalizedRecommendationID}, " +
                        $"ImageID={generatedImage?.ImageID}, " +
                        $"ImageStatus={imageStatus}, " +
                        $"ElapsedSeconds=" +
                        $"{(DateTime.UtcNow - startedAt).TotalSeconds:F1}",
                        lambdaContext);

                    return new RecommendationImageResolution
                    {
                        IsReady =
                            true,

                        WasRequested =
                            true,

                        RecommendationID =
                            normalizedRecommendationID,

                        ImageStatus =
                            "generated",

                        Image =
                            generatedImage
                    };
                }

                if (string.Equals(
                    imageStatus,
                    "failed",
                    StringComparison.OrdinalIgnoreCase))
                {
                    var imageError =
                        NormalizeValue(
                            recommendation.ImageError);

                    Logger.LogLine(
                        $"Recommendation image generation failed. " +
                        $"RecommendationID=" +
                        $"{normalizedRecommendationID}, " +
                        $"Error={imageError}",
                        lambdaContext);

                    return new RecommendationImageResolution
                    {
                        IsFailed =
                            true,

                        WasRequested =
                            true,

                        RecommendationID =
                            normalizedRecommendationID,

                        ImageStatus =
                            imageStatus,

                        Error =
                            FormatValue.NotEmptyValue(
                                imageError)
                                ? imageError
                                : "Image generation failed."
                    };
                }

                if (string.Equals(
                        imageStatus,
                        "not_requested",
                        StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(
                        imageStatus,
                        "not-requested",
                        StringComparison.OrdinalIgnoreCase))
                {
                    return new RecommendationImageResolution
                    {
                        WasRequested =
                            false,

                        RecommendationID =
                            normalizedRecommendationID,

                        ImageStatus =
                            imageStatus,

                        Error =
                            "No image was requested."
                    };
                }

                Logger.LogLine(
                    $"Waiting for recommendation image. " +
                    $"RecommendationID=" +
                    $"{normalizedRecommendationID}, " +
                    $"ImageStatus=" +
                    $"{(
                        string.IsNullOrWhiteSpace(imageStatus)
                            ? "unknown"
                            : imageStatus
                    )}, " +
                    $"RecommendationStatus=" +
                    $"{recommendationDb.Status}, " +
                    $"ElapsedSeconds=" +
                    $"{(DateTime.UtcNow - startedAt).TotalSeconds:F1}",
                    lambdaContext);

                await DelayUntilNextPollAsync(
                    pollInterval,
                    deadline,
                    cancellationToken);
            }

            Logger.LogLine(
                $"Timed out waiting for recommendation image. " +
                $"RecommendationID=" +
                $"{normalizedRecommendationID}, " +
                $"ImageStatus={lastStatus}, " +
                $"TimeoutSeconds={timeout.TotalSeconds:F0}",
                lambdaContext);

            return new RecommendationImageResolution
            {
                TimedOut =
                    true,

                WasRequested =
                    true,

                RecommendationID =
                    normalizedRecommendationID,

                ImageStatus =
                    lastStatus,

                Error =
                    "The image is still being generated."
            };
        }

        private static bool HasGeneratedImage(
            AIRecommendedImage image)
        {
            if (image == null)
                return false;

            return
                FormatValue.NotEmptyValue(
                    image.ImageUrl)
                ||
                FormatValue.NotEmptyValue(
                    image.ImageUri)
                ||
                (
                    FormatValue.NotEmptyValue(
                        image.S3Bucket)
                    &&
                    FormatValue.NotEmptyValue(
                        image.S3Key)
                );
        }

        private static AIRecommendedImage? NormalizeImage(
            AIRecommendedImage image)
        {
            if (image == null)
                return null;

            image.ImageID =
                NormalizeValue(
                    image.ImageID);

            image.ImageUrl =
                NormalizeValue(
                    image.ImageUrl);

            image.ImageUri =
                NormalizeValue(
                    image.ImageUri);

            image.S3Bucket =
                NormalizeValue(
                    image.S3Bucket);

            image.S3Key =
                NormalizeValue(
                    image.S3Key);

            image.Prompt =
                NormalizeValue(
                    image.Prompt);

            image.AltText =
                NormalizeValue(
                    image.AltText);

            return image;
        }

        private static string NormalizeValue(
            string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? string.Empty
                : value.Trim();
        }

        private static async Task
            DelayUntilNextPollAsync(
                TimeSpan pollInterval,
                DateTime deadline,
                CancellationToken cancellationToken)
        {
            var remaining =
                deadline - DateTime.UtcNow;

            if (remaining <= TimeSpan.Zero)
                return;

            var delay =
                pollInterval < remaining
                    ? pollInterval
                    : remaining;

            await Task.Delay(
                delay,
                cancellationToken);
        }
    }
}