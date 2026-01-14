using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Характеристика таксационного выдела(Layout1)
/// </summary>
public partial class SubcompartmentCharacteristics
{
    public long Id { get; set; }

    public int? Compartment { get; set; }

    public int? Subcompartment { get; set; }

    public int? SubcompartmentPart { get; set; }

    public int? UpdatingYear { get; set; }

    public int? TaxationYear { get; set; }

    public int? ProtectionCategory { get; set; }

    public int? RadioactiveZone { get; set; }

    public int? Relief { get; set; }

    public int? FunctionalZone { get; set; }

    public int? AgeGroup { get; set; }

    public int? SubcompartmentStock { get; set; }

    public int? EconomicSection { get; set; }

    public int? CuttingAgeCode { get; set; }

    public int? AgeClass { get; set; }

    public int? LandType { get; set; }

    public int? ProtectionAreas { get; set; }

    public string? Exposition { get; set; }

    public int? Steepness { get; set; }

    public int? Erosion { get; set; }

    public int? Level { get; set; }

    public int? FirstEconomicEvent { get; set; }

    public int? CuttingPercent { get; set; }

    public int? FirstCalcTechCardNumber { get; set; }

    public int? SecondEconomicEvent { get; set; }

    public int? SecondCalcTechCardNumber { get; set; }

    public int? ThirdEconomicEvent { get; set; }

    public int? ThirdCalcTechCardNumber { get; set; }

    public int? TargetSpecies { get; set; }

    public int? UnusedSecondLayerSign { get; set; }

    public int? DominantSpecies { get; set; }

    public string? Bonitet { get; set; }

    public string? ForestType { get; set; }

    public string? ForestGrowingCondType { get; set; }

    public int? CuttingYear { get; set; }

    public int? StumpAmount { get; set; }

    public int? PineAmount { get; set; }

    public int? StumpDiameter { get; set; }

    public int? ClutterStock { get; set; }

    public int? LiquidStock { get; set; }

    public int? DeadwoodStock { get; set; }

    public int? SoilTypologicalGroups { get; set; }

    public int? SpecialProtectedAreas { get; set; }

    public int? AdminRegion { get; set; }

    public double? SubcompartmentArea { get; set; }

    public double? CuttingType { get; set; }

    public int? Lflag { get; set; }

    public int? Ex { get; set; }

    public int? Firma { get; set; }

    public int? Restrictions { get; set; }

    public virtual ICollection<AgriculturalLand> AgriculturalLands { get; set; } = new List<AgriculturalLand>();

    public virtual ICollection<CompletedEconomicEvent> CompletedEconomicEvents { get; set; } = new List<CompletedEconomicEvent>();

    public virtual ICollection<DamagedPlant> DamagedPlants { get; set; } = new List<DamagedPlant>();

    public virtual ICollection<EconomicImpactAccessibility> EconomicImpactAccessibilities { get; set; } = new List<EconomicImpactAccessibility>();

    public virtual ICollection<ForestCulture> ForestCultures { get; set; } = new List<ForestCulture>();

    public virtual ICollection<Garden> Gardens { get; set; } = new List<Garden>();

    public virtual ICollection<GrassPlant> GrassPlants { get; set; } = new List<GrassPlant>();

    public virtual ICollection<Hydromelioration> Hydromeliorations { get; set; } = new List<Hydromelioration>();

    public virtual ICollection<LinearExtentLand> LinearExtentLands { get; set; } = new List<LinearExtentLand>();

    public virtual ICollection<NonWoodRawMaterial> NonWoodRawMaterials { get; set; } = new List<NonWoodRawMaterial>();

    public virtual ICollection<OtherForestsSubcategory> OtherForestsSubcategories { get; set; } = new List<OtherForestsSubcategory>();

    public virtual ICollection<Plantation> Plantations { get; set; } = new List<Plantation>();

    public virtual ICollection<PreviousForestManagementDatum> PreviousForestManagementData { get; set; } = new List<PreviousForestManagementDatum>();

    public virtual ICollection<RecreationalCharacteristic> RecreationalCharacteristics { get; set; } = new List<RecreationalCharacteristic>();

    public virtual ICollection<RedBookPlantsAnimal> RedBookPlantsAnimals { get; set; } = new List<RedBookPlantsAnimal>();

    public virtual ICollection<SelectionFeature> SelectionFeatures { get; set; } = new List<SelectionFeature>();

    public virtual ICollection<SelectionGrade> SelectionGrades { get; set; } = new List<SelectionGrade>();

    public virtual ICollection<Swamp> Swamps { get; set; } = new List<Swamp>();

    public virtual ICollection<Tapping> Tappings { get; set; } = new List<Tapping>();

    public virtual ICollection<TaxationCharacteristic> TaxationCharacteristics { get; set; } = new List<TaxationCharacteristic>();

    public virtual ICollection<TaxationThematicMap> TaxationThematicMaps { get; set; } = new List<TaxationThematicMap>();

    public virtual ICollection<Undergrowth> Undergrowths { get; set; } = new List<Undergrowth>();

    public virtual ICollection<Underwood> Underwoods { get; set; } = new List<Underwood>();

    public virtual ICollection<WoodLoss> WoodLosses { get; set; } = new List<WoodLoss>();
}
