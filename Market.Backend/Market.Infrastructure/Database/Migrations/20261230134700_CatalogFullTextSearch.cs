using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Market.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class CatalogFullTextSearch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Full-text DDL cannot run inside a transaction.
            migrationBuilder.Sql(
                """
                IF FULLTEXTSERVICEPROPERTY('IsFullTextInstalled') <> 1
                    THROW 50001, 'SQL Server Full-Text Search is not installed.', 1;

                IF NOT EXISTS (SELECT 1 FROM sys.fulltext_catalogs WHERE name = N'GameVaultCatalog')
                    CREATE FULLTEXT CATALOG [GameVaultCatalog] AS DEFAULT;
                """,
                suppressTransaction: true);

            migrationBuilder.Sql(
                """
                IF NOT EXISTS (SELECT 1 FROM sys.fulltext_indexes WHERE object_id = OBJECT_ID(N'dbo.Products'))
                    CREATE FULLTEXT INDEX ON [dbo].[Products]([Name], [Description])
                    KEY INDEX [PK_Products]
                    ON [GameVaultCatalog]
                    WITH CHANGE_TRACKING AUTO;
                """,
                suppressTransaction: true);

            migrationBuilder.Sql(
                """
                IF NOT EXISTS (SELECT 1 FROM sys.fulltext_indexes WHERE object_id = OBJECT_ID(N'dbo.Genres'))
                    CREATE FULLTEXT INDEX ON [dbo].[Genres]([Name])
                    KEY INDEX [PK_Genres]
                    ON [GameVaultCatalog]
                    WITH CHANGE_TRACKING AUTO;
                """,
                suppressTransaction: true);

            migrationBuilder.Sql(
                """
                IF NOT EXISTS (SELECT 1 FROM sys.fulltext_indexes WHERE object_id = OBJECT_ID(N'dbo.Publishers'))
                    CREATE FULLTEXT INDEX ON [dbo].[Publishers]([Name])
                    KEY INDEX [PK_Publishers]
                    ON [GameVaultCatalog]
                    WITH CHANGE_TRACKING AUTO;
                """,
                suppressTransaction: true);

            migrationBuilder.Sql(
                """
                IF NOT EXISTS (SELECT 1 FROM sys.fulltext_indexes WHERE object_id = OBJECT_ID(N'dbo.DeveloperStudios'))
                    CREATE FULLTEXT INDEX ON [dbo].[DeveloperStudios]([Name])
                    KEY INDEX [PK_DeveloperStudios]
                    ON [GameVaultCatalog]
                    WITH CHANGE_TRACKING AUTO;
                """,
                suppressTransaction: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF EXISTS (SELECT 1 FROM sys.fulltext_indexes WHERE object_id = OBJECT_ID(N'dbo.DeveloperStudios'))
                    DROP FULLTEXT INDEX ON [dbo].[DeveloperStudios];
                """,
                suppressTransaction: true);

            migrationBuilder.Sql(
                """
                IF EXISTS (SELECT 1 FROM sys.fulltext_indexes WHERE object_id = OBJECT_ID(N'dbo.Publishers'))
                    DROP FULLTEXT INDEX ON [dbo].[Publishers];
                """,
                suppressTransaction: true);

            migrationBuilder.Sql(
                """
                IF EXISTS (SELECT 1 FROM sys.fulltext_indexes WHERE object_id = OBJECT_ID(N'dbo.Genres'))
                    DROP FULLTEXT INDEX ON [dbo].[Genres];
                """,
                suppressTransaction: true);

            migrationBuilder.Sql(
                """
                IF EXISTS (SELECT 1 FROM sys.fulltext_indexes WHERE object_id = OBJECT_ID(N'dbo.Products'))
                    DROP FULLTEXT INDEX ON [dbo].[Products];
                """,
                suppressTransaction: true);

            migrationBuilder.Sql(
                """
                IF EXISTS (SELECT 1 FROM sys.fulltext_catalogs WHERE name = N'GameVaultCatalog')
                    DROP FULLTEXT CATALOG [GameVaultCatalog];
                """,
                suppressTransaction: true);
        }
    }
}
