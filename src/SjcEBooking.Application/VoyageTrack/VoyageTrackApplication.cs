// using SjcEBooking.Application.NoticeTrigger;
// using SjcEBooking.Application.NoticeTrigger.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Application.VoyageTrack.Dto;
// using SjcEBooking.DomainService.Share.App;
// using SjcEBooking.DomainService.Share.Repositories;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.VoyageTrack
// {
//     public class VoyageTrackApplication : SjcEBookingApplicationBase, IVoyageTrackApplication
//     {

//         private readonly IAppSqlServerRepository _appSqlServerRepository;


//         public VoyageTrackApplication(
//             IAppSqlServerRepository appSqlServerRepository
//             )
//         {
//             _appSqlServerRepository = appSqlServerRepository;
//         }

//         public async Task<List<VoyageTrackListOutput>> Getvoyage()
//         {
//             var output = new List<VoyageTrackListOutput>();
//             var dp = new Dapper.DynamicParameters();
//             var business_sql = await _appSqlServerRepository.QueryAsync<TakShipBusinessDtoOutput>(@"
// SELECT TOP 3 *
// FROM tak_ship_business order by Id asc ", dp);

//             List<TakShipBusinessDtoOutput> business = business_sql.ToList();

//             foreach (var item in business)
//             {
//                 var details_sql = await _appSqlServerRepository.QueryAsync<TakShipBusinessDetailsDtoOutput>(@"
// SELECT *
// FROM tak_ship_business_details where tak_ship_pk='"+item.pk+ "' order by start_time asc ", dp);


//                 var start_code_sql = await _appSqlServerRepository.QueryAsync<RlPortCodeDtoOutput>(@"
// SELECT * FROM [dbo].[rl_port_code] where rl_code='"+item.start_code+"' ", dp);


//                 RlPortCodeDtoOutput code_start= start_code_sql.FirstOrDefault();
//                 string start_code_name = code_start.rl_port_name;

//                 var end_code_sql = await _appSqlServerRepository.QueryAsync<RlPortCodeDtoOutput>(@"
// SELECT * FROM [dbo].[rl_port_code] where rl_code='" + item.end_code + "' ", dp);


//                 RlPortCodeDtoOutput end_code = end_code_sql.FirstOrDefault();

//                 string end_code_name = end_code.rl_port_name;

//                 var details= details_sql.ToList();
//                 VoyageTrackListOutput voyageTrackListOutput = new VoyageTrackListOutput();

//                 voyageTrackListOutput.start_code_name = start_code_name;
//                 voyageTrackListOutput.end_code_name = end_code_name;
//                 voyageTrackListOutput.voyage = item;
//                 voyageTrackListOutput.details = details.ToList();
//                 output.Add(voyageTrackListOutput);
//             }
//             return output;
//         }
//     }
// }
