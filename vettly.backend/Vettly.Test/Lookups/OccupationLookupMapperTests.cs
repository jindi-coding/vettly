// <copyright file="OccupationLookupMapperTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.Lookups
{
    using Vettly.Entities;
    using Vettly.Service;

    /// <summary>Covers mapping occupation entities to lookup DTOs, including category metadata, sorting, filtering, and the occupations lookup endpoint.</summary>
    public class OccupationLookupMapperTests
    {
        /// <summary>Verifies that an occupation entity is mapped to a lookup including its category identifier, code, and name.</summary>
        [Fact]
        public void CreateOccupationLookups_ReturnsOccupationListWithCategoryMetadata()
        {
            var occupations = OccupationLookupMapper.CreateOccupationLookups(
            [
                CreateOccupation(2, "COURIER", "Courier", CreateCategory(1, "LOGISTICS", "Logistics")),
            ]);

            var occupation = Assert.Single(occupations);
            Assert.Equal(2, occupation.Id);
            Assert.Equal("COURIER", occupation.Code);
            Assert.Equal("Courier", occupation.Name);
            Assert.Equal(1, occupation.CategoryId);
            Assert.Equal("LOGISTICS", occupation.CategoryCode);
            Assert.Equal("Logistics", occupation.CategoryName);
        }

        /// <summary>Verifies that occupation lookups are sorted by category then alphabetically by occupation name.</summary>
        [Fact]
        public void CreateOccupationLookups_SortsByCategoryThenOccupationName()
        {
            var logistics = CreateCategory(1, "LOGISTICS", "Logistics");
            var security = CreateCategory(2, "SECURITY", "Security");

            var occupations = OccupationLookupMapper.CreateOccupationLookups(
            [
                CreateOccupation(3, "GUARD", "Guard", security),
                CreateOccupation(2, "DRIVER", "Driver", logistics),
                CreateOccupation(1, "COURIER", "Courier", logistics),
            ]);

            Assert.Collection(
                occupations,
                occupation => Assert.Equal("Courier", occupation.Name),
                occupation => Assert.Equal("Driver", occupation.Name),
                occupation => Assert.Equal("Guard", occupation.Name));
        }

        /// <summary>Verifies that inactive occupations are excluded from the lookup results.</summary>
        [Fact]
        public void CreateOccupationLookups_ExcludesInactiveOccupations()
        {
            var logistics = CreateCategory(1, "LOGISTICS", "Logistics");

            var occupations = OccupationLookupMapper.CreateOccupationLookups(
            [
                CreateOccupation(1, "DRIVER", "Driver", logistics),
                CreateOccupation(2, "LOADER", "Loader", logistics, isActive: false),
            ]);

            var occupation = Assert.Single(occupations);
            Assert.Equal("Driver", occupation.Name);
        }

        /// <summary>Verifies that mapping an empty occupation collection returns an empty list of lookups.</summary>
        [Fact]
        public void CreateOccupationLookups_ReturnsEmptyListWhenNoOccupationsExist()
        {
            var occupations = OccupationLookupMapper.CreateOccupationLookups([]);

            Assert.Empty(occupations);
        }

        /// <summary>Verifies that the occupations lookup endpoint requires authentication and declares its response type.</summary>
        [Fact]
        public void GetOccupations_RequiresAuthenticatedUserAndDeclaresResponseType()
        {
            var source = File.ReadAllText(GetLookupsControllerPath());

            Assert.Contains("[HttpGet(RouteConstants.LookupOccupations)]", source);
            Assert.Contains("[Authorize]", source);
            Assert.Contains("[ProducesResponseType(200, Type = typeof(ResponseDto<List<OccupationLookupDto>>))]", source);
            Assert.Contains("Task<IActionResult> GetOccupations(CancellationToken cancellationToken)", source);
        }

        private static OccupationCategoryEntity CreateCategory(int id, string code, string name)
        {
            return new OccupationCategoryEntity
            {
                Id = id,
                Code = code,
                Name = name,
                CreatedUser = "Test",
                CreatedDate = DateTime.UtcNow,
                IsActive = true,
            };
        }

        private static OccupationEntity CreateOccupation(
            int id,
            string code,
            string name,
            OccupationCategoryEntity category,
            bool isActive = true)
        {
            return new OccupationEntity
            {
                Id = id,
                Code = code,
                Name = name,
                OccupationCategoryId = category.Id,
                OccupationCategory = category,
                CreatedUser = "Test",
                CreatedDate = DateTime.UtcNow,
                IsActive = isActive,
            };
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
