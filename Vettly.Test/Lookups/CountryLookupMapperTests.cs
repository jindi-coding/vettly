// <copyright file="CountryLookupMapperTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.Lookups
{
    using Vettly.Entities;
    using Vettly.Service;

    /// <summary>Covers mapping country entities to lookup DTOs, seed data, and the countries lookup endpoint.</summary>
    public class CountryLookupMapperTests
    {
        /// <summary>Verifies that a country entity is mapped to a lookup with all metadata fields preserved.</summary>
        [Fact]
        public void CreateCountryLookups_ReturnsCountryMetadata()
        {
            var countries = CountryLookupMapper.CreateCountryLookups(
            [
                CreateCountry(2195, "ZA", "South Africa", "+27", "ZAR", "Africa/Johannesburg"),
            ]);

            var country = Assert.Single(countries);
            Assert.Equal(2195, country.Id);
            Assert.Equal("ZA", country.Code);
            Assert.Equal("South Africa", country.Name);
            Assert.Equal("+27", country.Prefix);
            Assert.Equal("ZAR", country.Currency);
            Assert.Equal("Africa/Johannesburg", country.TimeZone);
        }

        /// <summary>Verifies that country lookups are sorted alphabetically by name.</summary>
        [Fact]
        public void CreateCountryLookups_SortsByName()
        {
            var countries = CountryLookupMapper.CreateCountryLookups(
            [
                CreateCountry(2, "ZA", "South Africa", "+27", "ZAR", "Africa/Johannesburg"),
                CreateCountry(1, "BW", "Botswana", "+267", "BWP", "Africa/Gaborone"),
            ]);

            Assert.Collection(
                countries,
                country => Assert.Equal("Botswana", country.Name),
                country => Assert.Equal("South Africa", country.Name));
        }

        /// <summary>Verifies that inactive countries are excluded from the lookup results.</summary>
        [Fact]
        public void CreateCountryLookups_ExcludesInactiveCountries()
        {
            var countries = CountryLookupMapper.CreateCountryLookups(
            [
                CreateCountry(1, "ZA", "South Africa", "+27", "ZAR", "Africa/Johannesburg"),
                CreateCountry(2, "ZW", "Zimbabwe", "+263", "ZWL", "Africa/Harare", isActive: false),
            ]);

            var country = Assert.Single(countries);
            Assert.Equal("South Africa", country.Name);
        }

        /// <summary>Verifies that mapping an empty country collection returns an empty list of lookups.</summary>
        [Fact]
        public void CreateCountryLookups_ReturnsEmptyListWhenNoCountriesExist()
        {
            var countries = CountryLookupMapper.CreateCountryLookups([]);

            Assert.Empty(countries);
        }

        /// <summary>Verifies that the country seeder includes South Africa with its expected fixed identifier and metadata.</summary>
        [Fact]
        public void CountrySeeder_ContainsSouthAfricaWithExpectedId()
        {
            var source = File.ReadAllText(GetCountrySeederPath());

            Assert.Contains("Id = 2195", source);
            Assert.Contains("Name = \"South Africa\"", source);
            Assert.Contains("Code = \"ZA\"", source);
            Assert.Contains("TimeZone = \"Africa/Johannesburg\"", source);
        }

        /// <summary>Verifies that the countries lookup endpoint requires authentication and declares its response type.</summary>
        [Fact]
        public void GetCountries_RequiresAuthenticatedUserAndDeclaresResponseType()
        {
            var source = File.ReadAllText(GetLookupsControllerPath());

            Assert.Contains("[HttpGet(RouteConstants.LookupCountries)]", source);
            Assert.Contains("[Authorize]", source);
            Assert.Contains("[ProducesResponseType(200, Type = typeof(ResponseDto<List<CountryLookupDto>>))]", source);
            Assert.Contains("Task<IActionResult> GetCountries(CancellationToken cancellationToken)", source);
        }

        private static CountryEntity CreateCountry(
            int id,
            string code,
            string name,
            string prefix,
            string currency,
            string timeZone,
            bool isActive = true)
        {
            return new CountryEntity
            {
                Id = id,
                Code = code,
                Name = name,
                Prefix = prefix,
                Currency = currency,
                TimeZone = timeZone,
                CreatedUser = "Test",
                CreatedDate = DateTime.UtcNow,
                IsActive = isActive,
            };
        }

        private static string GetCountrySeederPath()
        {
            return Path.GetFullPath(Path.Combine(
                AppContext.BaseDirectory,
                "..",
                "..",
                "..",
                "..",
                "Vettly.Data",
                "Context",
                "Extension",
                "CountrySeeder.cs"));
        }

        private static string GetLookupsControllerPath()
        {
            return Path.GetFullPath(Path.Combine(
                AppContext.BaseDirectory,
                "..",
                "..",
                "..",
                "..",
                "Vettly.Web",
                "Controllers",
                "LookupsController.cs"));
        }
    }
}
