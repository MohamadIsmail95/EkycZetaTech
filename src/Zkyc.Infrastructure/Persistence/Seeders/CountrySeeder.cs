using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Zkyc.Domain.Kyc.Generic;

namespace Zkyc.Infrastructure.Persistence.Seeders
{
    public sealed class CountrySeeder(
        IServiceScopeFactory scopeFactory,
        IHostEnvironment env,
        ILogger<CountrySeeder> logger
    ) : IHostedService
    {
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<ZkycDbContext>();

            // Check if countries already exist
            if (!env.IsDevelopment() || await db.Set<Country>().AnyAsync(cancellationToken))
            {
                logger.LogInformation("Seeding countries stopped: not in development environment or countries already exist.");
                return;
            }

            logger.LogInformation("Seeding countries into the database...");

            // Get continents
            var continents = await db.Set<Continent>().ToListAsync(cancellationToken);
            var africa = continents.First(c => c.Code == "AF");
            var asia = continents.First(c => c.Code == "AS");
            var europe = continents.First(c => c.Code == "EU");
            var northAmerica = continents.First(c => c.Code == "NA");
            var southAmerica = continents.First(c => c.Code == "SA");
            var oceania = continents.First(c => c.Code == "OC");
            var antarctica = continents.First(c => c.Code == "AN");

            var countries = new List<Country>
            {
                // Africa
                new Country { Id = Guid.NewGuid().ToString(), Name = "Algeria", Code = "DZA", PhoneExtension = "213", Icon = "https://flagcdn.com/w320/dz.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Angola", Code = "AGO", PhoneExtension = "244", Icon = "https://flagcdn.com/w320/ao.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Benin", Code = "BEN", PhoneExtension = "229", Icon = "https://flagcdn.com/w320/bj.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Botswana", Code = "BWA", PhoneExtension = "267", Icon = "https://flagcdn.com/w320/bw.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Burkina Faso", Code = "BFA", PhoneExtension = "226", Icon = "https://flagcdn.com/w320/bf.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Burundi", Code = "BDI", PhoneExtension = "257", Icon = "https://flagcdn.com/w320/bi.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Cameroon", Code = "CMR", PhoneExtension = "237", Icon = "https://flagcdn.com/w320/cm.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Cape Verde", Code = "CPV", PhoneExtension = "238", Icon = "https://flagcdn.com/w320/cv.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Central African Republic", Code = "CAF", PhoneExtension = "236", Icon = "https://flagcdn.com/w320/cf.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Chad", Code = "TCD", PhoneExtension = "235", Icon = "https://flagcdn.com/w320/td.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Comoros", Code = "COM", PhoneExtension = "269", Icon = "https://flagcdn.com/w320/km.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Congo", Code = "COG", PhoneExtension = "242", Icon = "https://flagcdn.com/w320/cg.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Democratic Republic of the Congo", Code = "COD", PhoneExtension = "243", Icon = "https://flagcdn.com/w320/cd.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Djibouti", Code = "DJI", PhoneExtension = "253", Icon = "https://flagcdn.com/w320/dj.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Egypt", Code = "EGY", PhoneExtension = "20", Icon = "https://flagcdn.com/w320/eg.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Equatorial Guinea", Code = "GNQ", PhoneExtension = "240", Icon = "https://flagcdn.com/w320/gq.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Eritrea", Code = "ERI", PhoneExtension = "291", Icon = "https://flagcdn.com/w320/er.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Ethiopia", Code = "ETH", PhoneExtension = "251", Icon = "https://flagcdn.com/w320/et.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Gabon", Code = "GAB", PhoneExtension = "241", Icon = "https://flagcdn.com/w320/ga.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Gambia", Code = "GMB", PhoneExtension = "220", Icon = "https://flagcdn.com/w320/gm.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Ghana", Code = "GHA", PhoneExtension = "233", Icon = "https://flagcdn.com/w320/gh.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Guinea", Code = "GIN", PhoneExtension = "224", Icon = "https://flagcdn.com/w320/gn.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Guinea-Bissau", Code = "GNB", PhoneExtension = "245", Icon = "https://flagcdn.com/w320/gw.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Ivory Coast", Code = "CIV", PhoneExtension = "225", Icon = "https://flagcdn.com/w320/ci.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Kenya", Code = "KEN", PhoneExtension = "254", Icon = "https://flagcdn.com/w320/ke.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Lesotho", Code = "LSO", PhoneExtension = "266", Icon = "https://flagcdn.com/w320/ls.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Liberia", Code = "LBR", PhoneExtension = "231", Icon = "https://flagcdn.com/w320/lr.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Libya", Code = "LBY", PhoneExtension = "218", Icon = "https://flagcdn.com/w320/ly.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Madagascar", Code = "MDG", PhoneExtension = "261", Icon = "https://flagcdn.com/w320/mg.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Malawi", Code = "MWI", PhoneExtension = "265", Icon = "https://flagcdn.com/w320/mw.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Mali", Code = "MLI", PhoneExtension = "223", Icon = "https://flagcdn.com/w320/ml.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Mauritania", Code = "MRT", PhoneExtension = "222", Icon = "https://flagcdn.com/w320/mr.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Mauritius", Code = "MUS", PhoneExtension = "230", Icon = "https://flagcdn.com/w320/mu.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Morocco", Code = "MAR", PhoneExtension = "212", Icon = "https://flagcdn.com/w320/ma.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Mozambique", Code = "MOZ", PhoneExtension = "258", Icon = "https://flagcdn.com/w320/mz.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Namibia", Code = "NAM", PhoneExtension = "264", Icon = "https://flagcdn.com/w320/na.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Niger", Code = "NER", PhoneExtension = "227", Icon = "https://flagcdn.com/w320/ne.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Nigeria", Code = "NGA", PhoneExtension = "234", Icon = "https://flagcdn.com/w320/ng.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Rwanda", Code = "RWA", PhoneExtension = "250", Icon = "https://flagcdn.com/w320/rw.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Sao Tome and Principe", Code = "STP", PhoneExtension = "239", Icon = "https://flagcdn.com/w320/st.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Senegal", Code = "SEN", PhoneExtension = "221", Icon = "https://flagcdn.com/w320/sn.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Seychelles", Code = "SYC", PhoneExtension = "248", Icon = "https://flagcdn.com/w320/sc.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Sierra Leone", Code = "SLE", PhoneExtension = "232", Icon = "https://flagcdn.com/w320/sl.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Somalia", Code = "SOM", PhoneExtension = "252", Icon = "https://flagcdn.com/w320/so.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "South Africa", Code = "ZAF", PhoneExtension = "27", Icon = "https://flagcdn.com/w320/za.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "South Sudan", Code = "SSD", PhoneExtension = "211", Icon = "https://flagcdn.com/w320/ss.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Sudan", Code = "SDN", PhoneExtension = "249", Icon = "https://flagcdn.com/w320/sd.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Swaziland", Code = "SWZ", PhoneExtension = "268", Icon = "https://flagcdn.com/w320/sz.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Tanzania", Code = "TZA", PhoneExtension = "255", Icon = "https://flagcdn.com/w320/tz.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Togo", Code = "TGO", PhoneExtension = "228", Icon = "https://flagcdn.com/w320/tg.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Tunisia", Code = "TUN", PhoneExtension = "216", Icon = "https://flagcdn.com/w320/tn.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Uganda", Code = "UGA", PhoneExtension = "256", Icon = "https://flagcdn.com/w320/ug.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Zambia", Code = "ZMB", PhoneExtension = "260", Icon = "https://flagcdn.com/w320/zm.png", ContinentId = africa.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Zimbabwe", Code = "ZWE", PhoneExtension = "263", Icon = "https://flagcdn.com/w320/zw.png", ContinentId = africa.Id },

                // Asia
                new Country { Id = Guid.NewGuid().ToString(), Name = "Afghanistan", Code = "AFG", PhoneExtension = "93", Icon = "https://flagcdn.com/w320/af.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Armenia", Code = "ARM", PhoneExtension = "374", Icon = "https://flagcdn.com/w320/am.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Azerbaijan", Code = "AZE", PhoneExtension = "994", Icon = "https://flagcdn.com/w320/az.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Bahrain", Code = "BHR", PhoneExtension = "973", Icon = "https://flagcdn.com/w320/bh.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Bangladesh", Code = "BGD", PhoneExtension = "880", Icon = "https://flagcdn.com/w320/bd.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Bhutan", Code = "BTN", PhoneExtension = "975", Icon = "https://flagcdn.com/w320/bt.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Brunei", Code = "BRN", PhoneExtension = "673", Icon = "https://flagcdn.com/w320/bn.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Cambodia", Code = "KHM", PhoneExtension = "855", Icon = "https://flagcdn.com/w320/kh.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "China", Code = "CHN", PhoneExtension = "86", Icon = "https://flagcdn.com/w320/cn.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Cyprus", Code = "CYP", PhoneExtension = "357", Icon = "https://flagcdn.com/w320/cy.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Georgia", Code = "GEO", PhoneExtension = "995", Icon = "https://flagcdn.com/w320/ge.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "India", Code = "IND", PhoneExtension = "91", Icon = "https://flagcdn.com/w320/in.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Indonesia", Code = "IDN", PhoneExtension = "62", Icon = "https://flagcdn.com/w320/id.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Iran", Code = "IRN", PhoneExtension = "98", Icon = "https://flagcdn.com/w320/ir.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Iraq", Code = "IRQ", PhoneExtension = "964", Icon = "https://flagcdn.com/w320/iq.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Israel", Code = "ISR", PhoneExtension = "972", Icon = "https://flagcdn.com/w320/il.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Japan", Code = "JPN", PhoneExtension = "81", Icon = "https://flagcdn.com/w320/jp.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Jordan", Code = "JOR", PhoneExtension = "962", Icon = "https://flagcdn.com/w320/jo.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Kazakhstan", Code = "KAZ", PhoneExtension = "7", Icon = "https://flagcdn.com/w320/kz.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Kuwait", Code = "KWT", PhoneExtension = "965", Icon = "https://flagcdn.com/w320/kw.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Kyrgyzstan", Code = "KGZ", PhoneExtension = "996", Icon = "https://flagcdn.com/w320/kg.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Laos", Code = "LAO", PhoneExtension = "856", Icon = "https://flagcdn.com/w320/la.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Lebanon", Code = "LBN", PhoneExtension = "961", Icon = "https://flagcdn.com/w320/lb.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Malaysia", Code = "MYS", PhoneExtension = "60", Icon = "https://flagcdn.com/w320/my.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Maldives", Code = "MDV", PhoneExtension = "960", Icon = "https://flagcdn.com/w320/mv.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Mongolia", Code = "MNG", PhoneExtension = "976", Icon = "https://flagcdn.com/w320/mn.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Myanmar", Code = "MMR", PhoneExtension = "95", Icon = "https://flagcdn.com/w320/mm.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Nepal", Code = "NPL", PhoneExtension = "977", Icon = "https://flagcdn.com/w320/np.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "North Korea", Code = "PRK", PhoneExtension = "850", Icon = "https://flagcdn.com/w320/kp.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Oman", Code = "OMN", PhoneExtension = "968", Icon = "https://flagcdn.com/w320/om.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Pakistan", Code = "PAK", PhoneExtension = "92", Icon = "https://flagcdn.com/w320/pk.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Palestine", Code = "PSE", PhoneExtension = "970", Icon = "https://flagcdn.com/w320/ps.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Philippines", Code = "PHL", PhoneExtension = "63", Icon = "https://flagcdn.com/w320/ph.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Qatar", Code = "QAT", PhoneExtension = "974", Icon = "https://flagcdn.com/w320/qa.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Saudi Arabia", Code = "SAU", PhoneExtension = "966", Icon = "https://flagcdn.com/w320/sa.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Singapore", Code = "SGP", PhoneExtension = "65", Icon = "https://flagcdn.com/w320/sg.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "South Korea", Code = "KOR", PhoneExtension = "82", Icon = "https://flagcdn.com/w320/kr.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Sri Lanka", Code = "LKA", PhoneExtension = "94", Icon = "https://flagcdn.com/w320/lk.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Syria", Code = "SYR", PhoneExtension = "963", Icon = "https://flagcdn.com/w320/sy.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Taiwan", Code = "TWN", PhoneExtension = "886", Icon = "https://flagcdn.com/w320/tw.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Tajikistan", Code = "TJK", PhoneExtension = "992", Icon = "https://flagcdn.com/w320/tj.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Thailand", Code = "THA", PhoneExtension = "66", Icon = "https://flagcdn.com/w320/th.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Timor-Leste", Code = "TLS", PhoneExtension = "670", Icon = "https://flagcdn.com/w320/tl.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Turkey", Code = "TUR", PhoneExtension = "90", Icon = "https://flagcdn.com/w320/tr.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Turkmenistan", Code = "TKM", PhoneExtension = "993", Icon = "https://flagcdn.com/w320/tm.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "United Arab Emirates", Code = "ARE", PhoneExtension = "971", Icon = "https://flagcdn.com/w320/ae.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Uzbekistan", Code = "UZB", PhoneExtension = "998", Icon = "https://flagcdn.com/w320/uz.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Vietnam", Code = "VNM", PhoneExtension = "84", Icon = "https://flagcdn.com/w320/vn.png", ContinentId = asia.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Yemen", Code = "YEM", PhoneExtension = "967", Icon = "https://flagcdn.com/w320/ye.png", ContinentId = asia.Id },

                // Europe
                new Country { Id = Guid.NewGuid().ToString(), Name = "Albania", Code = "ALB", PhoneExtension = "355", Icon = "https://flagcdn.com/w320/al.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Andorra", Code = "AND", PhoneExtension = "376", Icon = "https://flagcdn.com/w320/ad.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Austria", Code = "AUT", PhoneExtension = "43", Icon = "https://flagcdn.com/w320/at.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Belarus", Code = "BLR", PhoneExtension = "375", Icon = "https://flagcdn.com/w320/by.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Belgium", Code = "BEL", PhoneExtension = "32", Icon = "https://flagcdn.com/w320/be.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Bosnia and Herzegovina", Code = "BIH", PhoneExtension = "387", Icon = "https://flagcdn.com/w320/ba.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Bulgaria", Code = "BGR", PhoneExtension = "359", Icon = "https://flagcdn.com/w320/bg.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Croatia", Code = "HRV", PhoneExtension = "385", Icon = "https://flagcdn.com/w320/hr.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Czech Republic", Code = "CZE", PhoneExtension = "420", Icon = "https://flagcdn.com/w320/cz.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Denmark", Code = "DNK", PhoneExtension = "45", Icon = "https://flagcdn.com/w320/dk.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Estonia", Code = "EST", PhoneExtension = "372", Icon = "https://flagcdn.com/w320/ee.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Finland", Code = "FIN", PhoneExtension = "358", Icon = "https://flagcdn.com/w320/fi.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "France", Code = "FRA", PhoneExtension = "33", Icon = "https://flagcdn.com/w320/fr.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Germany", Code = "DEU", PhoneExtension = "49", Icon = "https://flagcdn.com/w320/de.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Greece", Code = "GRC", PhoneExtension = "30", Icon = "https://flagcdn.com/w320/gr.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Hungary", Code = "HUN", PhoneExtension = "36", Icon = "https://flagcdn.com/w320/hu.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Iceland", Code = "ISL", PhoneExtension = "354", Icon = "https://flagcdn.com/w320/is.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Ireland", Code = "IRL", PhoneExtension = "353", Icon = "https://flagcdn.com/w320/ie.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Italy", Code = "ITA", PhoneExtension = "39", Icon = "https://flagcdn.com/w320/it.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Kosovo", Code = "XKX", PhoneExtension = "383", Icon = "https://flagcdn.com/w320/xk.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Latvia", Code = "LVA", PhoneExtension = "371", Icon = "https://flagcdn.com/w320/lv.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Liechtenstein", Code = "LIE", PhoneExtension = "423", Icon = "https://flagcdn.com/w320/li.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Lithuania", Code = "LTU", PhoneExtension = "370", Icon = "https://flagcdn.com/w320/lt.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Luxembourg", Code = "LUX", PhoneExtension = "352", Icon = "https://flagcdn.com/w320/lu.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Macedonia", Code = "MKD", PhoneExtension = "389", Icon = "https://flagcdn.com/w320/mk.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Malta", Code = "MLT", PhoneExtension = "356", Icon = "https://flagcdn.com/w320/mt.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Moldova", Code = "MDA", PhoneExtension = "373", Icon = "https://flagcdn.com/w320/md.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Monaco", Code = "MCO", PhoneExtension = "377", Icon = "https://flagcdn.com/w320/mc.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Montenegro", Code = "MNE", PhoneExtension = "382", Icon = "https://flagcdn.com/w320/me.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Netherlands", Code = "NLD", PhoneExtension = "31", Icon = "https://flagcdn.com/w320/nl.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Norway", Code = "NOR", PhoneExtension = "47", Icon = "https://flagcdn.com/w320/no.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Poland", Code = "POL", PhoneExtension = "48", Icon = "https://flagcdn.com/w320/pl.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Portugal", Code = "PRT", PhoneExtension = "351", Icon = "https://flagcdn.com/w320/pt.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Romania", Code = "ROU", PhoneExtension = "40", Icon = "https://flagcdn.com/w320/ro.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Russia", Code = "RUS", PhoneExtension = "7", Icon = "https://flagcdn.com/w320/ru.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "San Marino", Code = "SMR", PhoneExtension = "378", Icon = "https://flagcdn.com/w320/sm.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Serbia", Code = "SRB", PhoneExtension = "381", Icon = "https://flagcdn.com/w320/rs.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Slovakia", Code = "SVK", PhoneExtension = "421", Icon = "https://flagcdn.com/w320/sk.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Slovenia", Code = "SVN", PhoneExtension = "386", Icon = "https://flagcdn.com/w320/si.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Spain", Code = "ESP", PhoneExtension = "34", Icon = "https://flagcdn.com/w320/es.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Sweden", Code = "SWE", PhoneExtension = "46", Icon = "https://flagcdn.com/w320/se.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Switzerland", Code = "CHE", PhoneExtension = "41", Icon = "https://flagcdn.com/w320/ch.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Ukraine", Code = "UKR", PhoneExtension = "380", Icon = "https://flagcdn.com/w320/ua.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "United Kingdom", Code = "GBR", PhoneExtension = "44", Icon = "https://flagcdn.com/w320/gb.png", ContinentId = europe.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Vatican City", Code = "VAT", PhoneExtension = "379", Icon = "https://flagcdn.com/w320/va.png", ContinentId = europe.Id },

                // North America
                new Country { Id = Guid.NewGuid().ToString(), Name = "Antigua and Barbuda", Code = "ATG", PhoneExtension = "1-268", Icon = "https://flagcdn.com/w320/ag.png", ContinentId = northAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Bahamas", Code = "BHS", PhoneExtension = "1-242", Icon = "https://flagcdn.com/w320/bs.png", ContinentId = northAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Barbados", Code = "BRB", PhoneExtension = "1-246", Icon = "https://flagcdn.com/w320/bb.png", ContinentId = northAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Belize", Code = "BLZ", PhoneExtension = "501", Icon = "https://flagcdn.com/w320/bz.png", ContinentId = northAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Canada", Code = "CAN", PhoneExtension = "1", Icon = "https://flagcdn.com/w320/ca.png", ContinentId = northAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Costa Rica", Code = "CRI", PhoneExtension = "506", Icon = "https://flagcdn.com/w320/cr.png", ContinentId = northAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Cuba", Code = "CUB", PhoneExtension = "53", Icon = "https://flagcdn.com/w320/cu.png", ContinentId = northAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Dominica", Code = "DMA", PhoneExtension = "1-767", Icon = "https://flagcdn.com/w320/dm.png", ContinentId = northAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Dominican Republic", Code = "DOM", PhoneExtension = "1-809", Icon = "https://flagcdn.com/w320/do.png", ContinentId = northAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "El Salvador", Code = "SLV", PhoneExtension = "503", Icon = "https://flagcdn.com/w320/sv.png", ContinentId = northAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Grenada", Code = "GRD", PhoneExtension = "1-473", Icon = "https://flagcdn.com/w320/gd.png", ContinentId = northAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Guatemala", Code = "GTM", PhoneExtension = "502", Icon = "https://flagcdn.com/w320/gt.png", ContinentId = northAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Haiti", Code = "HTI", PhoneExtension = "509", Icon = "https://flagcdn.com/w320/ht.png", ContinentId = northAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Honduras", Code = "HND", PhoneExtension = "504", Icon = "https://flagcdn.com/w320/hn.png", ContinentId = northAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Jamaica", Code = "JAM", PhoneExtension = "1-876", Icon = "https://flagcdn.com/w320/jm.png", ContinentId = northAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Mexico", Code = "MEX", PhoneExtension = "52", Icon = "https://flagcdn.com/w320/mx.png", ContinentId = northAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Nicaragua", Code = "NIC", PhoneExtension = "505", Icon = "https://flagcdn.com/w320/ni.png", ContinentId = northAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Panama", Code = "PAN", PhoneExtension = "507", Icon = "https://flagcdn.com/w320/pa.png", ContinentId = northAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Saint Kitts and Nevis", Code = "KNA", PhoneExtension = "1-869", Icon = "https://flagcdn.com/w320/kn.png", ContinentId = northAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Saint Lucia", Code = "LCA", PhoneExtension = "1-758", Icon = "https://flagcdn.com/w320/lc.png", ContinentId = northAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Saint Vincent and the Grenadines", Code = "VCT", PhoneExtension = "1-784", Icon = "https://flagcdn.com/w320/vc.png", ContinentId = northAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Trinidad and Tobago", Code = "TTO", PhoneExtension = "1-868", Icon = "https://flagcdn.com/w320/tt.png", ContinentId = northAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "United States", Code = "USA", PhoneExtension = "1", Icon = "https://flagcdn.com/w320/us.png", ContinentId = northAmerica.Id },

                // South America
                new Country { Id = Guid.NewGuid().ToString(), Name = "Argentina", Code = "ARG", PhoneExtension = "54", Icon = "https://flagcdn.com/w320/ar.png", ContinentId = southAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Bolivia", Code = "BOL", PhoneExtension = "591", Icon = "https://flagcdn.com/w320/bo.png", ContinentId = southAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Brazil", Code = "BRA", PhoneExtension = "55", Icon = "https://flagcdn.com/w320/br.png", ContinentId = southAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Chile", Code = "CHL", PhoneExtension = "56", Icon = "https://flagcdn.com/w320/cl.png", ContinentId = southAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Colombia", Code = "COL", PhoneExtension = "57", Icon = "https://flagcdn.com/w320/co.png", ContinentId = southAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Ecuador", Code = "ECU", PhoneExtension = "593", Icon = "https://flagcdn.com/w320/ec.png", ContinentId = southAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Guyana", Code = "GUY", PhoneExtension = "592", Icon = "https://flagcdn.com/w320/gy.png", ContinentId = southAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Paraguay", Code = "PRY", PhoneExtension = "595", Icon = "https://flagcdn.com/w320/py.png", ContinentId = southAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Peru", Code = "PER", PhoneExtension = "51", Icon = "https://flagcdn.com/w320/pe.png", ContinentId = southAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Suriname", Code = "SUR", PhoneExtension = "597", Icon = "https://flagcdn.com/w320/sr.png", ContinentId = southAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Uruguay", Code = "URY", PhoneExtension = "598", Icon = "https://flagcdn.com/w320/uy.png", ContinentId = southAmerica.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Venezuela", Code = "VEN", PhoneExtension = "58", Icon = "https://flagcdn.com/w320/ve.png", ContinentId = southAmerica.Id },

                // Oceania
                new Country { Id = Guid.NewGuid().ToString(), Name = "Australia", Code = "AUS", PhoneExtension = "61", Icon = "https://flagcdn.com/w320/au.png", ContinentId = oceania.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Fiji", Code = "FJI", PhoneExtension = "679", Icon = "https://flagcdn.com/w320/fj.png", ContinentId = oceania.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Kiribati", Code = "KIR", PhoneExtension = "686", Icon = "https://flagcdn.com/w320/ki.png", ContinentId = oceania.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Marshall Islands", Code = "MHL", PhoneExtension = "692", Icon = "https://flagcdn.com/w320/mh.png", ContinentId = oceania.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Micronesia", Code = "FSM", PhoneExtension = "691", Icon = "https://flagcdn.com/w320/fm.png", ContinentId = oceania.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Nauru", Code = "NRU", PhoneExtension = "674", Icon = "https://flagcdn.com/w320/nr.png", ContinentId = oceania.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "New Zealand", Code = "NZL", PhoneExtension = "64", Icon = "https://flagcdn.com/w320/nz.png", ContinentId = oceania.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Palau", Code = "PLW", PhoneExtension = "680", Icon = "https://flagcdn.com/w320/pw.png", ContinentId = oceania.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Papua New Guinea", Code = "PNG", PhoneExtension = "675", Icon = "https://flagcdn.com/w320/pg.png", ContinentId = oceania.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Samoa", Code = "WSM", PhoneExtension = "685", Icon = "https://flagcdn.com/w320/ws.png", ContinentId = oceania.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Solomon Islands", Code = "SLB", PhoneExtension = "677", Icon = "https://flagcdn.com/w320/sb.png", ContinentId = oceania.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Tonga", Code = "TON", PhoneExtension = "676", Icon = "https://flagcdn.com/w320/to.png", ContinentId = oceania.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Tuvalu", Code = "TUV", PhoneExtension = "688", Icon = "https://flagcdn.com/w320/tv.png", ContinentId = oceania.Id },
                new Country { Id = Guid.NewGuid().ToString(), Name = "Vanuatu", Code = "VUT", PhoneExtension = "678", Icon = "https://flagcdn.com/w320/vu.png", ContinentId = oceania.Id },

                // Antarctica
                new Country { Id = Guid.NewGuid().ToString(), Name = "Antarctica", Code = "ATA", PhoneExtension = "672", Icon = "https://flagcdn.com/w320/aq.png", ContinentId = antarctica.Id }
            };

            await db.Set<Country>().AddRangeAsync(countries, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Seeding countries completed successfully. Total countries: {Count}", countries.Count);
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
