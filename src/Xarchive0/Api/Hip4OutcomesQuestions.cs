using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xarchive0.Core;
using Xarchive0.Core.Exceptions;
using Xarchive0.Core.Models;
using Xarchive0.Core.Request;
using Xarchive0.Core.Response;
using Xarchive0.Errors;
using Xarchive0.Models;
using Xarchive0.Requests.Hip4OutcomesQuestions;

namespace Xarchive0.Api;

public sealed class Hip4OutcomesQuestions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Hip4OutcomesQuestions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get a single HIP-4 question
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseHip4Question"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip4QuestionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get one HIP-4 question grouping by question ID.
    /// </remarks>
    public Task<ApiResponseHip4Question> GetHip4Question(GetHip4QuestionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip4/questions/{question_id}"),
            [new TemplateParam("question_id", request.QuestionId)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseHip4Question>(),
            GetHip4QuestionError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List HIP-4 questions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseHip4QuestionArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListHip4QuestionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List HIP-4 question groupings. A question groups one or more binary outcome markets. Use cursor pagination for full crawls.
    /// </remarks>
    public Task<ApiResponseHip4QuestionArray> ListHip4Questions(ListHip4QuestionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip4/questions"),
            [],
            [new Param("cursor", request.Cursor), new Param("limit", request.Limit)],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseHip4QuestionArray>(),
            ListHip4QuestionsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
