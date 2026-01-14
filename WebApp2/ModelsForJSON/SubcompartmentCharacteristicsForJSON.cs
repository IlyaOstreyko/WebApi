using System.Text.Json.Serialization;
using Newtonsoft.Json;
using WebApp2.Models;

namespace WebApp2.ModelsForJSON
{
    [JsonObject(Title = "subcompartment_characteristic")]
    public class SubcompartmentCharacteristicsForJSON
    {
        //subcompartment_characteristics	Характеристика таксационного выдела

        [JsonPropertyName("id")]
        public long Id { get; set; }
        //[JsonPropertyName("compartment")]
        [System.Text.Json.Serialization.JsonIgnore]
        public int? Compartment { get; set; }
        //[JsonPropertyName("subcompartment")]
        public int? Subcompartment { get; set; }
        [JsonPropertyName("subcompartment_part")]
        public int? SubcompartmentPart { get; set; }
        [JsonPropertyName("updating_year")]
        public int? UpdatingYear { get; set; }
        [JsonPropertyName("taxation_year")]
        public int? TaxationYear { get; set; }
        [JsonPropertyName("protection_category")]
        public int? ProtectionCategory { get; set; }
        [JsonPropertyName("radioactive_zone")]
        public int? RadioactiveZone { get; set; }
        [JsonPropertyName("relief")]
        public int? Relief { get; set; }
        [JsonPropertyName("functional_zone")]
        public int? FunctionalZone { get; set; }
        [JsonPropertyName("age_group")]
        public int? AgeGroup { get; set; }
        [JsonPropertyName("subcompartment_stock")]
        public int? SubcompartmentStock { get; set; }
        [JsonPropertyName("economic_section")]
        public int? EconomicSection { get; set; }
        [JsonPropertyName("cutting_age_code")]
        public int? CuttingAgeCode { get; set; }
        [JsonPropertyName("age_class")]
        public int? AgeClass { get; set; }
        [JsonPropertyName("land_type")]
        public int? LandType { get; set; }
        [JsonPropertyName("protection_areas")]
        public int? ProtectionAreas { get; set; }
        [JsonPropertyName("exposition")]
        public string? Exposition { get; set; }
        [JsonPropertyName("steepness")]
        public int? Steepness { get; set; }
        [JsonPropertyName("erosion")]
        public int? Erosion { get; set; }
        [JsonPropertyName("level")]
        public int? Level { get; set; }
        [JsonPropertyName("first_economic_event")]
        public int? FirstEconomicEvent { get; set; }
        [JsonPropertyName("cutting_percent")]
        public int? CuttingPercent { get; set; }
        [JsonPropertyName("first_calc_tech_card_number")]
        public int? FirstCalcTechCardNumber { get; set; }
        [JsonPropertyName("second_economic_event")]
        public int? SecondEconomicEvent { get; set; }
        [JsonPropertyName("second_calc_tech_card_number")]
        public int? SecondCalcTechCardNumber { get; set; }
        [JsonPropertyName("third_economic_event")]
        public int? ThirdEconomicEvent { get; set; }
        [JsonPropertyName("third_calc_tech_card_number")]
        public int? ThirdCalcTechCardNumber { get; set; }
        [JsonPropertyName("target_species")]
        public int? TargetSpecies { get; set; }
        [JsonPropertyName("unused_second_layer_sign")]
        public int? UnusedSecondLayerSign { get; set; }
        [JsonPropertyName("dominant_species")]
        public int? DominantSpecies { get; set; }
        [JsonPropertyName("bonitet")]
        public string? Bonitet { get; set; }
        [JsonPropertyName("forest_type")]
        public string? ForestType { get; set; }
        [JsonPropertyName("forest_growing_cond_type")]
        public string? ForestGrowingCondType { get; set; }
        [JsonPropertyName("cutting_year")]
        public int? CuttingYear { get; set; }
        [JsonPropertyName("stump_amount")]
        public int? StumpAmount { get; set; }
        [JsonPropertyName("pine_amount")]
        public int? PineAmount { get; set; }
        [JsonPropertyName("stump_diameter")]
        public int? StumpDiameter { get; set; }
        [JsonPropertyName("clutter_stock")]
        public int? ClutterStock { get; set; }
        [JsonPropertyName("liquid_stock")]
        public int? LiquidStock { get; set; }
        [JsonPropertyName("deadwood_stock")]
        public int? DeadwoodStock { get; set; }
        [JsonPropertyName("soil_typological_groups")]
        public int? SoilTypologicalGroups { get; set; }
        [JsonPropertyName("special_protected_areas")]
        public int? SpecialProtectedAreas { get; set; }
        [JsonPropertyName("admin_region")]
        public int? AdminRegion { get; set; }
        [JsonPropertyName("subcompartment_area")]
        public double? SubcompartmentArea { get; set; }
        [JsonPropertyName("cutting_type")]
        public double? CuttingType { get; set; }
        [JsonPropertyName("lflag")]
        public int? Lflag { get; set; }
        [JsonPropertyName("ex")]
        public int? Ex { get; set; }
        [JsonPropertyName("firma")]
        public int? Firma { get; set; }
        [JsonPropertyName("restrictions")]
        public int? Restrictions { get; set; }
        [JsonPropertyName("agricultural_lands")]
        public virtual ICollection<AgriculturalLandForJSON> AgriculturalLands { get; set; } = new List<AgriculturalLandForJSON>();
        [JsonPropertyName("completed_economic_events")] 
        public virtual ICollection<CompletedEconomicEventForJSON> CompletedEconomicEvents { get; set; } = new List<CompletedEconomicEventForJSON>();
        [JsonPropertyName("damaged_plants")]
        public virtual ICollection<DamagedPlantForJSON> DamagedPlants { get; set; } = new List<DamagedPlantForJSON>();
        [JsonPropertyName("economic_impact_accessibility")] 
        public virtual ICollection<EconomicImpactAccessibilityForJSON> EconomicImpactAccessibilities { get; set; } = new List<EconomicImpactAccessibilityForJSON>();
        [JsonPropertyName("forest_cultures")]
        public virtual ICollection<ForestCultureForJSON> ForestCultures { get; set; } = new List<ForestCultureForJSON>();
        [JsonPropertyName("gardens")]
        public virtual ICollection<GardenForJSON> Gardens { get; set; } = new List<GardenForJSON>();
        [JsonPropertyName("grass_plants")]
        public virtual ICollection<GrassPlantForJSON> GrassPlants { get; set; } = new List<GrassPlantForJSON>();
        [JsonPropertyName("hydromelioration")]
        public virtual ICollection<HydromeliorationForJSON> Hydromeliorations { get; set; } = new List<HydromeliorationForJSON>();
        [JsonPropertyName("linear_extent_lands")]
        public virtual ICollection<LinearExtentLandForJSON> LinearExtentLands { get; set; } = new List<LinearExtentLandForJSON>();
        [JsonPropertyName("non_wood_raw_materials")]
        public virtual ICollection<NonWoodRawMaterialForJSON> NonWoodRawMaterials { get; set; } = new List<NonWoodRawMaterialForJSON>();
        [JsonPropertyName("other_forests_subcategories")]
        public virtual ICollection<OtherForestsSubcategoryForJSON> OtherForestsSubcategories { get; set; } = new List<OtherForestsSubcategoryForJSON>();
        [JsonPropertyName("plantations")]
        public virtual ICollection<PlantationForJSON> Plantations { get; set; } = new List<PlantationForJSON>();
        [JsonPropertyName("previous_forest_management_data")]
        public virtual ICollection<PreviousForestManagementDatumForJSON> PreviousForestManagementData { get; set; } = new List<PreviousForestManagementDatumForJSON>();
        [JsonPropertyName("recreational_characteristics")]
        public virtual ICollection<RecreationalCharacteristicForJSON> RecreationalCharacteristics { get; set; } = new List<RecreationalCharacteristicForJSON>();
        [JsonPropertyName("red_book_plants_animals")]
        public virtual ICollection<RedBookPlantsAnimalForJSON> RedBookPlantsAnimals { get; set; } = new List<RedBookPlantsAnimalForJSON>();
        [JsonPropertyName("selection_features")]
        public virtual ICollection<SelectionFeatureForJSON> SelectionFeatures { get; set; } = new List<SelectionFeatureForJSON>();
        [JsonPropertyName("selection_grades")]
        public virtual ICollection<SelectionGradeForJSON> SelectionGrades { get; set; } = new List<SelectionGradeForJSON>();
        [JsonPropertyName("swamps")]
        public virtual ICollection<SwampForJSON> Swamps { get; set; } = new List<SwampForJSON>();
        [JsonPropertyName("tapping")]
        public virtual ICollection<TappingForJSON> Tappings { get; set; } = new List<TappingForJSON>();
        [JsonPropertyName("taxation_characteristics")]
        public virtual ICollection<TaxationCharacteristicForJSON> TaxationCharacteristics { get; set; } = new List<TaxationCharacteristicForJSON>();
        [JsonPropertyName("taxation_thematic_maps")]
        public virtual ICollection<TaxationThematicMapForJSON> TaxationThematicMaps { get; set; } = new List<TaxationThematicMapForJSON>();
        [JsonPropertyName("undergrowth")]
        public virtual ICollection<UndergrowthForJSON> Undergrowths { get; set; } = new List<UndergrowthForJSON>();
        [JsonPropertyName("underwood")]
        public virtual ICollection<UnderwoodForJSON> Underwoods { get; set; } = new List<UnderwoodForJSON>();
        [JsonPropertyName("wood_losses")]
        public virtual ICollection<WoodLossForJSON> WoodLosses { get; set; } = new List<WoodLossForJSON>();
    }
}
