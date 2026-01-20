using WebApp2.Contexts;
using WebApp2.Interfaces;
using WebApp2.Models;
using WebApp2.ModelsForJSON;

namespace WebApp2.Repository
{
    public class LeshozRepository : ILeshozRepository
    {
        private BaseLeshozContext _applicationContext;
        public LeshozRepository(string nameDB)
        {
            _applicationContext = new BaseLeshozContext(nameDB);
        }

        public LeshozForJSON GetLeshozData()
        {
            LeshozForJSON leshozForJSON = new LeshozForJSON();

            List<Road> roads = _applicationContext.Roads.ToList();
            List<RoadForJSON> roadsForJSON = new List<RoadForJSON>();
            if (roads != null)
            {
                foreach (Road road in roads)
                {
                    RoadForJSON roadForJSON = new RoadForJSON(road);
                    roadsForJSON.Add(roadForJSON);
                }
            }
            leshozForJSON.Road = roadsForJSON;

            List<Hidroline> hidrolines = _applicationContext.Hidrolines.ToList();
            List<HidrolineForJSON> hidrolinesForJSON = new List<HidrolineForJSON>();
            if (hidrolines != null)
            {
                foreach (Hidroline hidroline in hidrolines)
                {
                    HidrolineForJSON hidrolineForJSON = new HidrolineForJSON(hidroline);
                    hidrolinesForJSON.Add(hidrolineForJSON);
                }
            }
            leshozForJSON.Hidroline = hidrolinesForJSON;

            List<Hidropoly> hidropolies = _applicationContext.Hidropolies.ToList();
            List<HidropolyForJSON> hidropoliesForJSON = new List<HidropolyForJSON>();
            if (hidropolies != null)
            {
                foreach (Hidropoly hidropoly in hidropolies)
                {
                    HidropolyForJSON hidropolyForJSON = new HidropolyForJSON(hidropoly);
                    hidropoliesForJSON.Add(hidropolyForJSON);
                }
            }
            leshozForJSON.Hidropoly = hidropoliesForJSON;

            List<ForestryBorder> forestryBorders = _applicationContext.ForestryBorders.ToList();
            List<ForestryBorderForJSON> forestryBordersForJSON = new List<ForestryBorderForJSON>();
            if (forestryBorders != null)
            {
                foreach (ForestryBorder forestryBorder in forestryBorders)
                {
                    ForestryBorderForJSON forestryBorderForJSON = new ForestryBorderForJSON(forestryBorder);
                    forestryBordersForJSON.Add(forestryBorderForJSON);
                }
            }
            leshozForJSON.ForestryBorder = forestryBordersForJSON;

            List<Pp> pps = _applicationContext.Pps.ToList();
            List<PpForJSON> ppsForJSON = new List<PpForJSON>();
            if (pps != null)
            {
                foreach (Pp pp in pps)
                {
                    PpForJSON ppForJSON = new PpForJSON(pp);
                    ppsForJSON.Add(ppForJSON);
                }
            }
            leshozForJSON.Pp = ppsForJSON;            

            List<Settlement> settlements = _applicationContext.Settlements.ToList();
            List<SettlementForJSON> settlementsForJSON = new List<SettlementForJSON>();
            if (settlements != null)
            {
                foreach (Settlement settlement in settlements)
                {
                    SettlementForJSON settlementForJSON = new SettlementForJSON(settlement);
                    settlementsForJSON.Add(settlementForJSON);
                }
            }

            leshozForJSON.Settlements = settlementsForJSON;

            List<Voz> vozs = _applicationContext.Vozs.ToList();
            List<VozForJSON> vozsForJSON = new List<VozForJSON>();
            if (vozs != null)
            {
                foreach (Voz voz in vozs)
                {
                    VozForJSON vozForJSON = new VozForJSON(voz);
                    vozsForJSON.Add(vozForJSON);
                }
            }
            leshozForJSON.Voz = vozsForJSON;

            if (leshozForJSON is null)
            {
                return leshozForJSON;
            }

            return leshozForJSON;
        }
    }
}
