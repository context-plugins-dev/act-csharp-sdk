using System.Net.Http;
using Act.Api;
using Act.Core;
using Act.Core.Configuration;
using Act.Core.Logging;
using Act.Core.Models;

namespace Act;

public sealed class ActClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    public ActClient(HttpClient httpClient, ActClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var httpStatusPolicy = new HttpStatusPolicy([]);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "ActClient/v1 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "v1"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var resiliencePipelineFactory = new ResiliencePipelineFactory(options.Retry, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("ACT_LOG"),
            "ActClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                httpStatusPolicy,
                headersFactory,
                resiliencePipelineFactory,
                httpLogger,
                options.Hooks,
                responseContexts);
    }

    public ActivitySeries ActivitySeries => field ??= new ActivitySeries(_rawClient, _server);

    public Analytics Analytics => field ??= new Analytics(_rawClient, _server);

    public Cors Cors => field ??= new Cors(_rawClient, _server);

    public Calendar Calendar => field ??= new Calendar(_rawClient, _server);

    public Companies Companies => field ??= new Companies(_rawClient, _server);

    public Configurations Configurations => field ??= new Configurations(_rawClient, _server);

    public Contacts Contacts => field ??= new Contacts(_rawClient, _server);

    public CustomEntities CustomEntities => field ??= new CustomEntities(_rawClient, _server);

    public Database Database => field ??= new Database(_rawClient, _server);

    public DocumentTypes DocumentTypes => field ??= new DocumentTypes(_rawClient, _server);

    public Documents Documents => field ??= new Documents(_rawClient, _server);

    public Geographics Geographics => field ??= new Geographics(_rawClient, _server);

    public Groups Groups => field ??= new Groups(_rawClient, _server);

    public History History => field ??= new History(_rawClient, _server);

    public HistoryTypes HistoryTypes => field ??= new HistoryTypes(_rawClient, _server);

    public Import Import => field ??= new Import(_rawClient, _server);

    public MarketingAutomations MarketingAutomations => field ??= new MarketingAutomations(_rawClient, _server);

    public MetadataInfo MetadataInfo => field ??= new MetadataInfo(_rawClient, _server);

    public Notes Notes => field ??= new Notes(_rawClient, _server);

    public Opportunities Opportunities => field ??= new Opportunities(_rawClient, _server);

    public Preferences Preferences => field ??= new Preferences(_rawClient, _server);

    public Products Products => field ??= new Products(_rawClient, _server);

    public SecondaryContacts SecondaryContacts => field ??= new SecondaryContacts(_rawClient, _server);

    public SupplementalFiles SupplementalFiles => field ??= new SupplementalFiles(_rawClient, _server);

    public SyncData SyncData => field ??= new SyncData(_rawClient, _server);

    public SystemApi SystemApi => field ??= new SystemApi(_rawClient, _server);

    public TaskTypes TaskTypes => field ??= new TaskTypes(_rawClient, _server);

    public Tasks Tasks => field ??= new Tasks(_rawClient, _server);

    public Teams Teams => field ??= new Teams(_rawClient, _server);

    public Users Users => field ??= new Users(_rawClient, _server);

    public WebhooksApi WebhooksApi => field ??= new WebhooksApi(_rawClient, _server);
}
