using AutoMapper;
using WebApp2.Models;
using WebApp2.ModelsForJSON;

namespace WebApp2.Mappers
{
    public class ApiProfile : Profile
    {
        public ApiProfile()
        {
            CreateMap<SubcompartmentCharacteristics, SubcompartmentCharacteristicsForJSON>().ReverseMap();
            CreateMap<AgriculturalLand, AgriculturalLandForJSON>().ReverseMap();
            CreateMap<CompletedEconomicEvent, CompletedEconomicEventForJSON>().ReverseMap();
            CreateMap<DamagedPlant, DamagedPlantForJSON>().ReverseMap();
            CreateMap<EconomicImpactAccessibility, EconomicImpactAccessibilityForJSON>().ReverseMap();
            CreateMap<ForestCulture, ForestCultureForJSON>().ReverseMap();
            CreateMap<Garden, GardenForJSON>().ReverseMap();
            //CreateMap<GrassPlant, GrassPlantForJSON>().ReverseMap();

            CreateMap<GrassPlant, GrassPlantForJSON>().ForMember(d => d.GrassPlantsTypes,o => o.MapFrom(s => s.GrassPlantsTypes.FirstOrDefault()))
                .ReverseMap().ForMember(d => d.GrassPlantsTypes,o => o.Ignore());

            CreateMap<Hydromelioration, HydromeliorationForJSON>().ReverseMap();
            CreateMap<LinearExtentLand, LinearExtentLandForJSON>().ReverseMap();
            CreateMap<NonWoodRawMaterial, NonWoodRawMaterialForJSON>().ReverseMap();
            CreateMap<OtherForestsSubcategory, OtherForestsSubcategoryForJSON>().ReverseMap();
            CreateMap<Plantation, PlantationForJSON>().ReverseMap();
            CreateMap<PreviousForestManagementDatum, PreviousForestManagementDatumForJSON>().ReverseMap();
            CreateMap<RecreationalCharacteristic, RecreationalCharacteristicForJSON>().ReverseMap();
            CreateMap<RedBookPlantsAnimal, RedBookPlantsAnimalForJSON>().ReverseMap();
            CreateMap<SelectionFeature, SelectionFeatureForJSON>().ReverseMap();
            CreateMap<SelectionGrade, SelectionGradeForJSON>().ReverseMap();
            CreateMap<Swamp, SwampForJSON>().ReverseMap();
            CreateMap<Tapping, TappingForJSON>().ReverseMap();
            CreateMap<TaxationCharacteristic, TaxationCharacteristicForJSON>().ReverseMap();
            CreateMap<TaxationThematicMap, TaxationThematicMapForJSON>().ReverseMap();
            CreateMap<Undergrowth, UndergrowthForJSON>().ReverseMap();
            CreateMap<Underwood, UnderwoodForJSON>().ReverseMap();
            CreateMap<WoodLoss, WoodLossForJSON>().ReverseMap();

            CreateMap<GrassPlantsType, GrassPlantsTypeForJSON>().ReverseMap();
            
        }
    }
}
