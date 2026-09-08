using Marten;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FizzWare.NBuilder;
using blastcms.web.Data;

namespace blastcms.web.tests
{
    internal static class DatabaseInitialization
    {
        public static IEnumerable<BlogArticle> GeneratedBlogArticles;
        public static IEnumerable<ContentTag> GeneratedContentTags;
        public static IEnumerable<LandingPage> GeneratedLandingPages;
        public static IEnumerable<FeedArticle> GeneratedFeedArticles;
        public static IEnumerable<UrlRedirect> GeneratedUrlRedirects;
        public static IEnumerable<SitemapItem> GeneratedSitemapItems;
        public static IEnumerable<BlastTenant> GeneratedBlastTenants;
        public static IEnumerable<EmailTemplate> GeneratedEmailTemplates;

        public static async Task InitializeDatabase(this DocumentStore documentStore)
        {
            await LoadBlogArticles(documentStore);
            await LoadContentTags(documentStore);
            await LoadLandingPages(documentStore);
            await LoadFeedArticless(documentStore);
            await LoadUrlRedirects(documentStore);
            await LoadSitemapItems(documentStore);
            await LoadBlastTenantItems(documentStore);
            await LoadEmailTemplates(documentStore);
        }

        private static async Task LoadBlogArticles(DocumentStore documentStore)
        {
            GeneratedBlogArticles = Builder<BlogArticle>.CreateListOfSize(100)
                .Build();

            GeneratedBlogArticles.OrderBy(o => o.Title).Last().Tags = new List<string> { "POP", "XX" };

            await documentStore.BulkInsertAsync("test-tenant-1", GeneratedBlogArticles.ToArray(), BulkInsertMode.InsertsOnly, 100);

        }

        private static async Task LoadContentTags(DocumentStore documentStore)
        {

            GeneratedContentTags = Builder<ContentTag>.CreateListOfSize(100)
                .Build();

            await documentStore.BulkInsertAsync("test-tenant-1", GeneratedContentTags.ToArray(), BulkInsertMode.InsertsOnly, 100);
        }

        private static async Task LoadLandingPages(DocumentStore documentStore)
        {

            GeneratedLandingPages = Builder<LandingPage>.CreateListOfSize(100)
                .Build();

            await documentStore.BulkInsertAsync("test-tenant-1", GeneratedLandingPages.ToArray(), BulkInsertMode.InsertsOnly, 100);
        }

        private static async Task LoadFeedArticless(DocumentStore documentStore)
        {

            GeneratedFeedArticles = Builder<FeedArticle>.CreateListOfSize(100)
                .Build();

            await documentStore.BulkInsertAsync("test-tenant-1", GeneratedFeedArticles.ToArray(), BulkInsertMode.InsertsOnly, 100);
        }

        private static async Task LoadUrlRedirects(DocumentStore documentStore)
        {

            GeneratedUrlRedirects = Builder<UrlRedirect>.CreateListOfSize(100)
                .Build();

            await documentStore.BulkInsertAsync("test-tenant-1", GeneratedUrlRedirects.ToArray(), BulkInsertMode.InsertsOnly, 100);
        }
        private static async Task LoadSitemapItems(DocumentStore documentStore)
        {

            GeneratedSitemapItems = Builder<SitemapItem>.CreateListOfSize(100)
                .Build();

            await documentStore.BulkInsertAsync("test-tenant-1", GeneratedSitemapItems.ToArray(), BulkInsertMode.InsertsOnly, 100);
        }

        private static async Task LoadBlastTenantItems(DocumentStore documentStore)
        {
            GeneratedBlastTenants = Builder<BlastTenant>.CreateListOfSize(100)
                    .TheFirst(1).With(x => x.Identifier, "test-tenant-1")
                .Build();

            await documentStore.BulkInsertAsync(GeneratedBlastTenants.ToArray(), BulkInsertMode.InsertsOnly, 100);
        }

        private static async Task LoadEmailTemplates(DocumentStore documentStore)
        {
            GeneratedEmailTemplates = Builder<EmailTemplate>.CreateListOfSize(100)
                .TheFirst(1).With(x => x.Name, "email")
            .Build();

            await documentStore.BulkInsertAsync(GeneratedEmailTemplates.ToArray(), BulkInsertMode.InsertsOnly, 100);
        }
    }
}
