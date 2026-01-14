using AutoMapper;
using WebApp2.Contexts;
using WebApp2.Interfaces;
using WebApp2.Models;
using WebApp2.ModelsForJSON;
using WebApp2.Mappers;
using Microsoft.EntityFrameworkCore;

namespace WebApp2.Repository
{
    public class SubcompartmentCharacteristicsRepository : ISubcompartmentCharacteristicsRepository<SubcompartmentCharacteristics>
    {
        private BaseLeshozContext _applicationContext;
        private IMapper _mapper;
        public SubcompartmentCharacteristicsRepository(string nameDB)
        {
            _applicationContext = new BaseLeshozContext(nameDB);
            var config = new AutoMapper.MapperConfiguration(cfg =>
            {
                cfg.AddProfile<ApiProfile>();
            });

            _mapper = config.CreateMapper();
        }
        public List<SubcompartmentCharacteristics> GetAllSubcompartmentCharacteristics()
        {
            List<SubcompartmentCharacteristics> subcompartmentCharacteristics = new List<SubcompartmentCharacteristics>();
            subcompartmentCharacteristics = _applicationContext.SubcompartmentCharacteristics.ToList();

            if (subcompartmentCharacteristics is null)
            {
                return subcompartmentCharacteristics;
            }

            return subcompartmentCharacteristics;
        }

        public List<SubcompartmentCharacteristicsForJSON> GetAllSubcompartmentCharacteristicsForJSON()
        {
            List<SubcompartmentCharacteristics> subcompartmentCharacteristics = _applicationContext.SubcompartmentCharacteristics.ToList();
            List<SubcompartmentCharacteristicsForJSON> subcompartmentCharacteristicsForJSON = new List<SubcompartmentCharacteristicsForJSON>();
            subcompartmentCharacteristicsForJSON = _mapper.Map<List<SubcompartmentCharacteristicsForJSON>>(subcompartmentCharacteristics);
            var agriculturalLands = _mapper.Map<List<AgriculturalLandForJSON>>(_applicationContext.AgriculturalLands.ToList());
            var completedEconomicEvents = _mapper.Map<List<CompletedEconomicEventForJSON>>(_applicationContext.CompletedEconomicEvents.ToList());
            var damagedPlants = _mapper.Map<List<DamagedPlantForJSON>>( _applicationContext.DamagedPlants.ToList());
            var economicImpactAccessibilities = _mapper.Map<List<EconomicImpactAccessibilityForJSON>>( _applicationContext.EconomicImpactAccessibilities.ToList());
            var forestCultures = _mapper.Map<List<ForestCultureForJSON>>( _applicationContext.ForestCultures.ToList());
            var gardens = _mapper.Map<List<GardenForJSON>>( _applicationContext.Gardens.ToList());
            // у grassPlants есть ICollection<GrassPlantsTypeForJSON>
            var grassPlants = _mapper.Map<List<GrassPlantForJSON>>( _applicationContext.GrassPlants.Include(x => x.GrassPlantsTypes).ToList());

            var hydromeliorations = _mapper.Map<List<HydromeliorationForJSON>>( _applicationContext.Hydromeliorations.ToList());
            var linearExtentLands = _mapper.Map<List<LinearExtentLandForJSON>>( _applicationContext.LinearExtentLands.ToList());
            var nonWoodRawMaterials = _mapper.Map<List<NonWoodRawMaterialForJSON>>( _applicationContext.NonWoodRawMaterials.ToList());
            var otherForestsSubcategories = _mapper.Map<List<OtherForestsSubcategoryForJSON>>( _applicationContext.OtherForestsSubcategories.ToList());
            var plantations = _mapper.Map<List<PlantationForJSON>>( _applicationContext.Plantations.ToList());
            var previousForestManagementData = _mapper.Map<List<PreviousForestManagementDatumForJSON>>( _applicationContext.PreviousForestManagementData.ToList());
            var recreationalCharacteristics = _mapper.Map<List<RecreationalCharacteristicForJSON>>( _applicationContext.RecreationalCharacteristics.ToList());
            var redBookPlantsAnimals = _mapper.Map<List<RedBookPlantsAnimalForJSON>>( _applicationContext.RedBookPlantsAnimals.ToList());
            var selectionFeatures = _mapper.Map<List<SelectionFeatureForJSON>>( _applicationContext.SelectionFeatures.ToList());
            var selectionGrades = _mapper.Map<List<SelectionGradeForJSON>>( _applicationContext.SelectionGrades.ToList());
            var swamps = _mapper.Map<List<SwampForJSON>>( _applicationContext.Swamps.ToList());
            var tappings = _mapper.Map<List<TappingForJSON>>( _applicationContext.Tappings.ToList());
            var taxationCharacteristics = _mapper.Map<List<TaxationCharacteristicForJSON>>( _applicationContext.TaxationCharacteristics.ToList());
            var taxationThematicMaps = _mapper.Map<List<TaxationThematicMapForJSON>>( _applicationContext.TaxationThematicMaps.ToList());
            var undergrowths = _mapper.Map<List<UndergrowthForJSON>>( _applicationContext.Undergrowths.ToList());
            var underwoods = _mapper.Map<List<UnderwoodForJSON>>( _applicationContext.Underwoods.ToList());
            var woodLosses = _mapper.Map<List<WoodLossForJSON>>( _applicationContext.WoodLosses.ToList());
            //var agriculturalLands = _applicationContext.AgriculturalLands.ToList();
            //var completedEconomicEvents = _applicationContext.CompletedEconomicEvents.ToList();
            //var damagedPlants = _applicationContext.DamagedPlants.ToList();
            //var economicImpactAccessibilities = _applicationContext.EconomicImpactAccessibilities.ToList();
            //var forestCultures = _applicationContext.ForestCultures.ToList();
            //var gardens = _applicationContext.Gardens.ToList();
            //var grassPlants = _applicationContext.GrassPlants.ToList();
            //var hydromeliorations = _applicationContext.Hydromeliorations.ToList();
            //var linearExtentLands = _applicationContext.LinearExtentLands.ToList();
            //var nonWoodRawMaterials = _applicationContext.NonWoodRawMaterials.ToList();
            //var otherForestsSubcategories = _applicationContext.OtherForestsSubcategories.ToList();
            //var plantations = _applicationContext.Plantations.ToList();
            //var previousForestManagementData = _applicationContext.PreviousForestManagementData.ToList();
            //var recreationalCharacteristics = _applicationContext.RecreationalCharacteristics.ToList();
            //var redBookPlantsAnimals = _applicationContext.RedBookPlantsAnimals.ToList();
            //var selectionFeatures = _applicationContext.SelectionFeatures.ToList();
            //var selectionGrades = _applicationContext.SelectionGrades.ToList();
            //var swamps = _applicationContext.Swamps.ToList();
            //var tappings = _applicationContext.Tappings.ToList();
            //var taxationCharacteristics = _applicationContext.TaxationCharacteristics.ToList();
            //var taxationThematicMaps = _applicationContext.TaxationThematicMaps.ToList();
            //var undergrowths = _applicationContext.Undergrowths.ToList();
            //var underwoods = _applicationContext.Underwoods.ToList();
            //var woodLosses = _applicationContext.WoodLosses.ToList();

            // Присваиваем все коллекции через универсальный метод
            AssignCollection(subcompartmentCharacteristicsForJSON, agriculturalLands, x => x.SubcompartmentCharacteristicsId, (p, c) => p.AgriculturalLands = c);
            AssignCollection(subcompartmentCharacteristicsForJSON, completedEconomicEvents, x => x.SubcompartmentCharacteristicsId, (p, c) => p.CompletedEconomicEvents = c);
            AssignCollection(subcompartmentCharacteristicsForJSON, damagedPlants, x => x.SubcompartmentCharacteristicsId, (p, c) => p.DamagedPlants = c);
            AssignCollection(subcompartmentCharacteristicsForJSON, economicImpactAccessibilities, x => x.SubcompartmentCharacteristicsId, (p, c) => p.EconomicImpactAccessibilities = c);
            AssignCollection(subcompartmentCharacteristicsForJSON, forestCultures, x => x.SubcompartmentCharacteristicsId, (p, c) => p.ForestCultures = c);
            AssignCollection(subcompartmentCharacteristicsForJSON, gardens, x => x.SubcompartmentCharacteristicsId, (p, c) => p.Gardens = c);
            AssignCollection(subcompartmentCharacteristicsForJSON, grassPlants, x => x.SubcompartmentCharacteristicsId, (p, c) => p.GrassPlants = c);
            AssignCollection(subcompartmentCharacteristicsForJSON, hydromeliorations, x => x.SubcompartmentCharacteristicsId, (p, c) => p.Hydromeliorations = c);
            AssignCollection(subcompartmentCharacteristicsForJSON, linearExtentLands, x => x.SubcompartmentCharacteristicsId, (p, c) => p.LinearExtentLands = c);
            AssignCollection(subcompartmentCharacteristicsForJSON, nonWoodRawMaterials, x => x.SubcompartmentCharacteristicsId, (p, c) => p.NonWoodRawMaterials = c);
            AssignCollection(subcompartmentCharacteristicsForJSON, otherForestsSubcategories, x => x.SubcompartmentCharacteristicsId, (p, c) => p.OtherForestsSubcategories = c);
            AssignCollection(subcompartmentCharacteristicsForJSON, plantations, x => x.SubcompartmentCharacteristicsId, (p, c) => p.Plantations = c);
            AssignCollection(subcompartmentCharacteristicsForJSON, previousForestManagementData, x => x.SubcompartmentCharacteristicsId, (p, c) => p.PreviousForestManagementData = c);
            AssignCollection(subcompartmentCharacteristicsForJSON, recreationalCharacteristics, x => x.SubcompartmentCharacteristicsId, (p, c) => p.RecreationalCharacteristics = c);
            AssignCollection(subcompartmentCharacteristicsForJSON, redBookPlantsAnimals, x => x.SubcompartmentCharacteristicsId, (p, c) => p.RedBookPlantsAnimals = c);
            AssignCollection(subcompartmentCharacteristicsForJSON, selectionFeatures, x => x.SubcompartmentCharacteristicsId, (p, c) => p.SelectionFeatures = c);
            AssignCollection(subcompartmentCharacteristicsForJSON, selectionGrades, x => x.SubcompartmentCharacteristicsId, (p, c) => p.SelectionGrades = c);
            AssignCollection(subcompartmentCharacteristicsForJSON, swamps, x => x.SubcompartmentCharacteristicsId, (p, c) => p.Swamps = c);
            AssignCollection(subcompartmentCharacteristicsForJSON, tappings, x => x.SubcompartmentCharacteristicsId, (p, c) => p.Tappings = c);
            AssignCollection(subcompartmentCharacteristicsForJSON, taxationCharacteristics, x => x.SubcompartmentCharacteristicsId, (p, c) => p.TaxationCharacteristics = c);
            AssignCollection(subcompartmentCharacteristicsForJSON, taxationThematicMaps, x => x.SubcompartmentCharacteristicsId, (p, c) => p.TaxationThematicMaps = c);
            AssignCollection(subcompartmentCharacteristicsForJSON, undergrowths, x => x.SubcompartmentCharacteristicsId, (p, c) => p.Undergrowths = c);
            AssignCollection(subcompartmentCharacteristicsForJSON, underwoods, x => x.SubcompartmentCharacteristicsId, (p, c) => p.Underwoods = c);
            AssignCollection(subcompartmentCharacteristicsForJSON, woodLosses, x => x.SubcompartmentCharacteristicsId, (p, c) => p.WoodLosses = c);
            
            
            if (subcompartmentCharacteristics is null)
            {
                return subcompartmentCharacteristicsForJSON;
            }

            return subcompartmentCharacteristicsForJSON;
        }
        void AssignCollection<TChild>(
            List<SubcompartmentCharacteristicsForJSON> parents,
            List<TChild> children,
            Func<TChild, long> parentIdSelector,
            Action<SubcompartmentCharacteristicsForJSON, List<TChild>> assignAction)
        {
            var dict = children.GroupBy(parentIdSelector)
                               .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var parent in parents)
            {
                assignAction(parent, dict.TryGetValue(parent.Id, out var list) ? list : new List<TChild>());
            }
        }
        public List<SubcompartmentCharacteristicsForJSON> GetAllSubcompartmentCharacteristicsForJSON2()
        {
            // Выгружаем все SubcompartmentCharacteristics
            var subcompartmentCharacteristics = _applicationContext.SubcompartmentCharacteristics.ToList();

            // Выгружаем все дочерние коллекции
            var agriculturalLands = _applicationContext.AgriculturalLands.ToList();
            var completedEconomicEvents = _applicationContext.CompletedEconomicEvents.ToList();
            var damagedPlants = _applicationContext.DamagedPlants.ToList();
            var economicImpactAccessibilities = _applicationContext.EconomicImpactAccessibilities.ToList();
            var forestCultures = _applicationContext.ForestCultures.ToList();
            var gardens = _applicationContext.Gardens.ToList();
            var grassPlants = _applicationContext.GrassPlants.ToList();
            var hydromeliorations = _applicationContext.Hydromeliorations.ToList();
            var linearExtentLands = _applicationContext.LinearExtentLands.ToList();
            var nonWoodRawMaterials = _applicationContext.NonWoodRawMaterials.ToList();
            var otherForestsSubcategories = _applicationContext.OtherForestsSubcategories.ToList();
            var plantations = _applicationContext.Plantations.ToList();
            var previousForestManagementData = _applicationContext.PreviousForestManagementData.ToList();
            var recreationalCharacteristics = _applicationContext.RecreationalCharacteristics.ToList();
            var redBookPlantsAnimals = _applicationContext.RedBookPlantsAnimals.ToList();
            var selectionFeatures = _applicationContext.SelectionFeatures.ToList();
            var selectionGrades = _applicationContext.SelectionGrades.ToList();
            var swamps = _applicationContext.Swamps.ToList();
            var tappings = _applicationContext.Tappings.ToList();
            var taxationCharacteristics = _applicationContext.TaxationCharacteristics.ToList();
            var taxationThematicMaps = _applicationContext.TaxationThematicMaps.ToList();
            var undergrowths = _applicationContext.Undergrowths.ToList();
            var underwoods = _applicationContext.Underwoods.ToList();
            var woodLosses = _applicationContext.WoodLosses.ToList();

            // Создаём словари для быстрого поиска
            var agriculturalLandsDict = agriculturalLands.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                                         .ToDictionary(g => g.Key, g => g.ToList());

            var completedEconomicEventsDict = completedEconomicEvents.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                                                     .ToDictionary(g => g.Key, g => g.ToList());

            var damagedPlantsDict = damagedPlants.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                                 .ToDictionary(g => g.Key, g => g.ToList());

            // … и так далее для всех коллекций
            var economicImpactAccessibilitiesDict = economicImpactAccessibilities.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                                                                 .ToDictionary(g => g.Key, g => g.ToList());

            var forestCulturesDict = forestCultures.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                                   .ToDictionary(g => g.Key, g => g.ToList());

            var gardensDict = gardens.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                     .ToDictionary(g => g.Key, g => g.ToList());

            var grassPlantsDict = grassPlants.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                             .ToDictionary(g => g.Key, g => g.ToList());

            var hydromeliorationsDict = hydromeliorations.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                                         .ToDictionary(g => g.Key, g => g.ToList());

            var linearExtentLandsDict = linearExtentLands.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                                         .ToDictionary(g => g.Key, g => g.ToList());

            var nonWoodRawMaterialsDict = nonWoodRawMaterials.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                                             .ToDictionary(g => g.Key, g => g.ToList());

            var otherForestsSubcategoriesDict = otherForestsSubcategories.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                                                         .ToDictionary(g => g.Key, g => g.ToList());

            var plantationsDict = plantations.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                             .ToDictionary(g => g.Key, g => g.ToList());

            var previousForestManagementDataDict = previousForestManagementData.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                                                               .ToDictionary(g => g.Key, g => g.ToList());

            var recreationalCharacteristicsDict = recreationalCharacteristics.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                                                             .ToDictionary(g => g.Key, g => g.ToList());

            var redBookPlantsAnimalsDict = redBookPlantsAnimals.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                                               .ToDictionary(g => g.Key, g => g.ToList());

            var selectionFeaturesDict = selectionFeatures.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                                         .ToDictionary(g => g.Key, g => g.ToList());

            var selectionGradesDict = selectionGrades.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                                     .ToDictionary(g => g.Key, g => g.ToList());

            var swampsDict = swamps.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                   .ToDictionary(g => g.Key, g => g.ToList());

            var tappingsDict = tappings.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                       .ToDictionary(g => g.Key, g => g.ToList());

            var taxationCharacteristicsDict = taxationCharacteristics.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                                                       .ToDictionary(g => g.Key, g => g.ToList());

            var taxationThematicMapsDict = taxationThematicMaps.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                                               .ToDictionary(g => g.Key, g => g.ToList());

            var undergrowthsDict = undergrowths.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                               .ToDictionary(g => g.Key, g => g.ToList());

            var underwoodsDict = underwoods.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                           .ToDictionary(g => g.Key, g => g.ToList());

            var woodLossesDict = woodLosses.GroupBy(a => a.SubcompartmentCharacteristicsId)
                                           .ToDictionary(g => g.Key, g => g.ToList());

            // Присваиваем все коллекции каждому SubcompartmentCharacteristics
            foreach (var sub in subcompartmentCharacteristics)
            {
                sub.AgriculturalLands = agriculturalLandsDict.TryGetValue(sub.Id, out var aL) ? aL : new List<AgriculturalLand>();
                sub.CompletedEconomicEvents = completedEconomicEventsDict.TryGetValue(sub.Id, out var cE) ? cE : new List<CompletedEconomicEvent>();
                sub.DamagedPlants = damagedPlantsDict.TryGetValue(sub.Id, out var dP) ? dP : new List<DamagedPlant>();
                sub.EconomicImpactAccessibilities = economicImpactAccessibilitiesDict.TryGetValue(sub.Id, out var eIA) ? eIA : new List<EconomicImpactAccessibility>();
                sub.ForestCultures = forestCulturesDict.TryGetValue(sub.Id, out var fC) ? fC : new List<ForestCulture>();
                sub.Gardens = gardensDict.TryGetValue(sub.Id, out var g) ? g : new List<Garden>();
                sub.GrassPlants = grassPlantsDict.TryGetValue(sub.Id, out var gP) ? gP : new List<GrassPlant>();
                sub.Hydromeliorations = hydromeliorationsDict.TryGetValue(sub.Id, out var hM) ? hM : new List<Hydromelioration>();
                sub.LinearExtentLands = linearExtentLandsDict.TryGetValue(sub.Id, out var lEL) ? lEL : new List<LinearExtentLand>();
                sub.NonWoodRawMaterials = nonWoodRawMaterialsDict.TryGetValue(sub.Id, out var nWRM) ? nWRM : new List<NonWoodRawMaterial>();
                sub.OtherForestsSubcategories = otherForestsSubcategoriesDict.TryGetValue(sub.Id, out var oFS) ? oFS : new List<OtherForestsSubcategory>();
                sub.Plantations = plantationsDict.TryGetValue(sub.Id, out var p) ? p : new List<Plantation>();
                sub.PreviousForestManagementData = previousForestManagementDataDict.TryGetValue(sub.Id, out var pFMD) ? pFMD : new List<PreviousForestManagementDatum>();
                sub.RecreationalCharacteristics = recreationalCharacteristicsDict.TryGetValue(sub.Id, out var rC) ? rC : new List<RecreationalCharacteristic>();
                sub.RedBookPlantsAnimals = redBookPlantsAnimalsDict.TryGetValue(sub.Id, out var rB) ? rB : new List<RedBookPlantsAnimal>();
                sub.SelectionFeatures = selectionFeaturesDict.TryGetValue(sub.Id, out var sF) ? sF : new List<SelectionFeature>();
                sub.SelectionGrades = selectionGradesDict.TryGetValue(sub.Id, out var sG) ? sG : new List<SelectionGrade>();
                sub.Swamps = swampsDict.TryGetValue(sub.Id, out var s) ? s : new List<Swamp>();
                sub.Tappings = tappingsDict.TryGetValue(sub.Id, out var t) ? t : new List<Tapping>();
                sub.TaxationCharacteristics = taxationCharacteristicsDict.TryGetValue(sub.Id, out var tC) ? tC : new List<TaxationCharacteristic>();
                sub.TaxationThematicMaps = taxationThematicMapsDict.TryGetValue(sub.Id, out var tTM) ? tTM : new List<TaxationThematicMap>();
                sub.Undergrowths = undergrowthsDict.TryGetValue(sub.Id, out var u) ? u : new List<Undergrowth>();
                sub.Underwoods = underwoodsDict.TryGetValue(sub.Id, out var uW) ? uW : new List<Underwood>();
                sub.WoodLosses = woodLossesDict.TryGetValue(sub.Id, out var wL) ? wL : new List<WoodLoss>();
            }
            List<SubcompartmentCharacteristicsForJSON> subcompartmentCharacteristicsForJSON = new List<SubcompartmentCharacteristicsForJSON>();
            subcompartmentCharacteristicsForJSON = _mapper.Map<List<SubcompartmentCharacteristicsForJSON>>(subcompartmentCharacteristics);
            if (subcompartmentCharacteristics is null)
            {
                return subcompartmentCharacteristicsForJSON;
            }

            return subcompartmentCharacteristicsForJSON;
        }
    }
}
