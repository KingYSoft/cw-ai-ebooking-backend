using Facade.AspNetCore.Mvc.Authorization;
using Facade.Core.Web;
using SjcEBooking.Web.Core.Controllers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using SjcEBooking.SqlServer.EntityFrameworkCore;
using SjcEBooking.Application.Seed;

namespace SjcEBooking.Web.Host.Controllers
{
    [Route("scripts")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class ScriptsController : SjcEBookingControllerBase
    {
        private readonly SjcEBookingSqlServerDbMigrator _migrator;
        private readonly SeedDbHelper _seedDbHelper;

        public ScriptsController(SjcEBookingSqlServerDbMigrator migrator,
            SeedDbHelper seedDbHelper
         )
        {
            _migrator = migrator;
            _seedDbHelper = seedDbHelper;
        }

        [Route("migration")]
        [HttpGet]
        [NoToken]
        public async Task<JsonResponse> Migration(string seed)
        {
            _migrator.CreateOrMigrate();
            if (seed == "1")
            {
                // await _seedDbHelper.Create();
            }
            else if (seed == "2")
            {
                await _seedDbHelper.ExcelImportPortInfo();
            }
            await Task.CompletedTask;
            return new JsonResponse();
        }
    }
}
