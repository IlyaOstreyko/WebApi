using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using WebApp2.Models;

namespace WebApp2.Contexts;

public partial class BaseLeshozContext : DbContext
{
    string NameDB = "";
    string ConnectionStrings = "Host=192.168.12.230;Username=postgres;Password=manager;Database=jitkovichi";
    public BaseLeshozContext(string nameDB)
    {
        NameDB = nameDB;
    }
    public BaseLeshozContext()
    {
    }

    public BaseLeshozContext(DbContextOptions<BaseLeshozContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AgriculturalLand> AgriculturalLands { get; set; }

    public virtual DbSet<Area> Areas { get; set; }

    public virtual DbSet<AreaDatum> AreaData { get; set; }

    public virtual DbSet<AreaLine> AreaLines { get; set; }

    public virtual DbSet<AreaPoint> AreaPoints { get; set; }

    public virtual DbSet<Compartment> Compartments { get; set; }

    public virtual DbSet<CompletedEconomicEvent> CompletedEconomicEvents { get; set; }

    public virtual DbSet<DamagedPlant> DamagedPlants { get; set; }

    public virtual DbSet<EconomicImpactAccessibility> EconomicImpactAccessibilities { get; set; }

    public virtual DbSet<ForestCulture> ForestCultures { get; set; }

    public virtual DbSet<ForestCulturesArea> ForestCulturesAreas { get; set; }

    public virtual DbSet<ForestryBorder> ForestryBorders { get; set; }

    public virtual DbSet<Garden> Gardens { get; set; }

    public virtual DbSet<GrassPlant> GrassPlants { get; set; }

    public virtual DbSet<GrassPlantsType> GrassPlantsTypes { get; set; }

    public virtual DbSet<Hidroline> Hidrolines { get; set; }

    public virtual DbSet<Hidropoly> Hidropolies { get; set; }

    public virtual DbSet<Hydromelioration> Hydromeliorations { get; set; }

    public virtual DbSet<LayerStyle> LayerStyles { get; set; }

    public virtual DbSet<LinearExtentLand> LinearExtentLands { get; set; }

    public virtual DbSet<NonWoodRawMaterial> NonWoodRawMaterials { get; set; }

    public virtual DbSet<OtherForestsSubcategory> OtherForestsSubcategories { get; set; }

    public virtual DbSet<Plantation> Plantations { get; set; }

    public virtual DbSet<Pp> Pps { get; set; }

    public virtual DbSet<PreviousForestManagementDatum> PreviousForestManagementData { get; set; }

    public virtual DbSet<RecreationalCharacteristic> RecreationalCharacteristics { get; set; }

    public virtual DbSet<RedBookPlantsAnimal> RedBookPlantsAnimals { get; set; }

    public virtual DbSet<Road> Roads { get; set; }

    public virtual DbSet<SelectionFeature> SelectionFeatures { get; set; }

    public virtual DbSet<SelectionGrade> SelectionGrades { get; set; }

    public virtual DbSet<Settlement> Settlements { get; set; }

    public virtual DbSet<Subcompartment> Subcompartments { get; set; }

    public virtual DbSet<SubcompartmentCharacteristics> SubcompartmentCharacteristics { get; set; }

    public virtual DbSet<Swamp> Swamps { get; set; }

    public virtual DbSet<Tapping> Tappings { get; set; }

    public virtual DbSet<TaxationCharacteristic> TaxationCharacteristics { get; set; }

    public virtual DbSet<TaxationThematicMap> TaxationThematicMaps { get; set; }

    public virtual DbSet<Tree> Trees { get; set; }

    public virtual DbSet<TreesNotCutting> TreesNotCuttings { get; set; }

    public virtual DbSet<TreesTrfHeight> TreesTrfHeights { get; set; }

    public virtual DbSet<Undergrowth> Undergrowths { get; set; }

    public virtual DbSet<Underwood> Underwoods { get; set; }

    public virtual DbSet<Voz> Vozs { get; set; }

    public virtual DbSet<WoodLoss> WoodLosses { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    { 
        if(NameDB == "")
        {
            ConnectionStrings = "Host=192.168.12.230;Username=postgres;Password=manager;Database=jitkovichi";
        }
        else
        {
            
            ConnectionStrings = "Host=192.168.12.230;Username=postgres;Password=manager;Database=" + NameDB;
        }
        optionsBuilder.UseNpgsql(ConnectionStrings, x => x.UseNetTopologySuite()); 
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("postgis");

        modelBuilder.Entity<AgriculturalLand>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("agricultural_lands_pkey");

            entity.ToTable("agricultural_lands", tb => tb.HasComment("Сельскохозяйственные земли(Layout17)"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Condition).HasColumnName("condition");
            entity.Property(e => e.LandQuality).HasColumnName("land_quality");
            entity.Property(e => e.OvergrowthPercent).HasColumnName("overgrowth_percent");
            entity.Property(e => e.Species).HasColumnName("species");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");
            entity.Property(e => e.Type).HasColumnName("type");
            entity.Property(e => e.UserNumber).HasColumnName("user_number");
            entity.Property(e => e.Yield).HasColumnName("yield");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.AgriculturalLands)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("agricultural_lands_subcompartment_characteristics_id_fkey");
        });

        modelBuilder.Entity<Area>(entity =>
        {
            entity.HasKey(e => e.Uid).HasName("area_pkey");

            entity.ToTable("area");

            entity.HasIndex(e => e.Geom, "area_geom_geom_idx").HasMethod("gist");

            entity.Property(e => e.Uid)
                .HasMaxLength(254)
                .HasColumnName("uid");
            entity.Property(e => e.Area1).HasColumnName("area");
            entity.Property(e => e.Cuttingtyp)
                .HasMaxLength(500)
                .HasColumnName("cuttingtyp");
            entity.Property(e => e.Date)
                .HasMaxLength(254)
                .HasColumnName("date");
            entity.Property(e => e.Fio)
                .HasMaxLength(254)
                .HasColumnName("fio");
            entity.Property(e => e.Geom)
                .HasColumnType("geometry(MultiPolygon,32635)")
                .HasColumnName("geom");
            entity.Property(e => e.Info)
                .HasMaxLength(254)
                .HasColumnName("info");
            entity.Property(e => e.Leshos).HasColumnName("leshos");
            entity.Property(e => e.LeshosText)
                .HasMaxLength(254)
                .HasColumnName("leshos_text");
            entity.Property(e => e.LesnichText)
                .HasMaxLength(254)
                .HasColumnName("lesnich_text");
            entity.Property(e => e.Num)
                .HasMaxLength(254)
                .HasColumnName("num");
            entity.Property(e => e.NumKv)
                .HasColumnType("character varying")
                .HasColumnName("num_kv");
            entity.Property(e => e.NumLch).HasColumnName("num_lch");
            entity.Property(e => e.NumVds)
                .HasMaxLength(254)
                .HasColumnName("num_vds");
            entity.Property(e => e.Usetype)
                .HasMaxLength(254)
                .HasColumnName("usetype");
            entity.Property(e => e.VedomstvoText)
                .HasMaxLength(254)
                .HasColumnName("vedomstvo_text");
        });

        modelBuilder.Entity<AreaDatum>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("area_data");

            entity.Property(e => e.AreaUid).HasColumnName("area_uid");
            entity.Property(e => e.BindingPointX)
                .HasColumnType("character varying")
                .HasColumnName("binding_point_x");
            entity.Property(e => e.BindingPointY)
                .HasColumnType("character varying")
                .HasColumnName("binding_point_y");
            entity.Property(e => e.CoordType).HasColumnName("coord_type");
            entity.Property(e => e.MagneticInclination).HasColumnName("magnetic_inclination");
            entity.Property(e => e.TableType).HasColumnName("table_type");
        });

        modelBuilder.Entity<AreaLine>(entity =>
        {
            entity.HasKey(e => e.Uid).HasName("area_line_pk");

            entity.ToTable("area_line");

            entity.HasIndex(e => e.Geom, "area_line_geom_geom_idx").HasMethod("gist");

            entity.Property(e => e.Uid)
                .HasMaxLength(254)
                .HasColumnName("uid");
            entity.Property(e => e.Geom)
                .HasColumnType("geometry(MultiLineString,32635)")
                .HasColumnName("geom");
        });

        modelBuilder.Entity<AreaPoint>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("area_points");

            entity.Property(e => e.AreaUid).HasColumnName("area_uid");
            entity.Property(e => e.PointNumber).HasColumnName("point_number");
            entity.Property(e => e.PointType)
                .HasColumnType("character varying")
                .HasColumnName("point_type");
            entity.Property(e => e.PointX)
                .HasColumnType("character varying")
                .HasColumnName("point_x");
            entity.Property(e => e.PointY)
                .HasColumnType("character varying")
                .HasColumnName("point_y");
        });

        modelBuilder.Entity<Compartment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("compartments_pkey");

            entity.ToTable("compartments");

            entity.HasIndex(e => e.Geom, "compartments_geom_geom_idx").HasMethod("gist");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Area).HasColumnName("area");
            entity.Property(e => e.Areadoc).HasColumnName("areadoc");
            entity.Property(e => e.Classcode)
                .HasMaxLength(10)
                .HasColumnName("classcode");
            entity.Property(e => e.Delta).HasColumnName("delta");
            entity.Property(e => e.Geom)
                .HasColumnType("geometry(Geometry,32635)")
                .HasColumnName("geom");
            entity.Property(e => e.Name)
                .HasMaxLength(40)
                .HasColumnName("name");
            entity.Property(e => e.NameCode)
                .HasMaxLength(40)
                .HasColumnName("name_code");
            entity.Property(e => e.Notice)
                .HasMaxLength(40)
                .HasColumnName("notice");
            entity.Property(e => e.NumKv).HasColumnName("num_kv");
            entity.Property(e => e.NumLch).HasColumnName("num_lch");
        });

        modelBuilder.Entity<CompletedEconomicEvent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("completed_economic_events_pkey");

            entity.ToTable("completed_economic_events", tb => tb.HasComment("Выполненные хозяйственные мероприятия(Layout15)"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Area)
                .HasPrecision(12, 1)
                .HasColumnName("area");
            entity.Property(e => e.Event).HasColumnName("event");
            entity.Property(e => e.ExecutionAnalysis).HasColumnName("execution_analysis");
            entity.Property(e => e.Grade).HasColumnName("grade");
            entity.Property(e => e.OrderNumber).HasColumnName("order_number");
            entity.Property(e => e.QualityReductionFactors).HasColumnName("quality_reduction_factors");
            entity.Property(e => e.Stock).HasColumnName("stock");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");
            entity.Property(e => e.WoodSpecies).HasColumnName("wood_species");
            entity.Property(e => e.Year).HasColumnName("year");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.CompletedEconomicEvents)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("completed_economic_events_subcompartment_characteristics_i_fkey");
        });

        modelBuilder.Entity<DamagedPlant>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("damaged_plants_pkey");

            entity.ToTable("damaged_plants", tb => tb.HasComment("Повреждение насаждения(Layout12)"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DamageType).HasColumnName("damage_type");
            entity.Property(e => e.DamageYear).HasColumnName("damage_year");
            entity.Property(e => e.DamagedSpecies).HasColumnName("damaged_species");
            entity.Property(e => e.FirstDamageLevel).HasColumnName("first_damage_level");
            entity.Property(e => e.FirstPest).HasColumnName("first_pest");
            entity.Property(e => e.OrderNumber).HasColumnName("order_number");
            entity.Property(e => e.SecondDamageLevel).HasColumnName("second_damage_level");
            entity.Property(e => e.SecondPest).HasColumnName("second_pest");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.DamagedPlants)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("damaged_plants_subcompartment_characteristics_id_fkey");
        });

        modelBuilder.Entity<EconomicImpactAccessibility>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("economic_impact_accessibility_pkey");

            entity.ToTable("economic_impact_accessibility", tb => tb.HasComment("Доступность для хозяйственного воздействия(Layout28)"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AvailabilitySign).HasColumnName("availability_sign");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.EconomicImpactAccessibilities)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("economic_impact_accessibility_subcompartment_characteristi_fkey");
        });

        modelBuilder.Entity<ForestCulture>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("forest_cultures_pkey");

            entity.ToTable("forest_cultures", tb => tb.HasComment("Лесные культуры(Layout11)"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Amount)
                .HasPrecision(12, 2)
                .HasColumnName("amount");
            entity.Property(e => e.Condition).HasColumnName("condition");
            entity.Property(e => e.CreationMethod).HasColumnName("creation_method");
            entity.Property(e => e.CreationYear).HasColumnName("creation_year");
            entity.Property(e => e.DeathReason).HasColumnName("death_reason");
            entity.Property(e => e.OrderNumber).HasColumnName("order_number");
            entity.Property(e => e.RowSpacing)
                .HasPrecision(12, 2)
                .HasColumnName("row_spacing");
            entity.Property(e => e.SpacingInRow)
                .HasPrecision(12, 2)
                .HasColumnName("spacing_in_row");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");
            entity.Property(e => e.TillageMethod).HasColumnName("tillage_method");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.ForestCultures)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("forest_cultures_subcompartment_characteristics_id_fkey");
        });

        modelBuilder.Entity<ForestCulturesArea>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("forest_cultures_area");

            entity.Property(e => e.Area).HasColumnName("area");
            entity.Property(e => e.Cuttingtyp)
                .HasMaxLength(500)
                .HasColumnName("cuttingtyp");
            entity.Property(e => e.Date)
                .HasMaxLength(254)
                .HasColumnName("date");
            entity.Property(e => e.Fio)
                .HasMaxLength(254)
                .HasColumnName("fio");
            entity.Property(e => e.Geom)
                .HasColumnType("geometry(MultiPolygon,32635)")
                .HasColumnName("geom");
            entity.Property(e => e.Info)
                .HasMaxLength(254)
                .HasColumnName("info");
            entity.Property(e => e.Leshos).HasColumnName("leshos");
            entity.Property(e => e.LeshosText)
                .HasMaxLength(254)
                .HasColumnName("leshos_text");
            entity.Property(e => e.LesnichText)
                .HasMaxLength(254)
                .HasColumnName("lesnich_text");
            entity.Property(e => e.Num)
                .HasMaxLength(254)
                .HasColumnName("num");
            entity.Property(e => e.NumKv)
                .HasColumnType("character varying")
                .HasColumnName("num_kv");
            entity.Property(e => e.NumLch).HasColumnName("num_lch");
            entity.Property(e => e.NumVds)
                .HasMaxLength(254)
                .HasColumnName("num_vds");
            entity.Property(e => e.Uid)
                .HasMaxLength(254)
                .HasColumnName("uid");
            entity.Property(e => e.Usetype)
                .HasMaxLength(254)
                .HasColumnName("usetype");
            entity.Property(e => e.VedomstvoText)
                .HasMaxLength(254)
                .HasColumnName("vedomstvo_text");
        });

        modelBuilder.Entity<ForestryBorder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("forestry_borders_pkey");

            entity.ToTable("forestry_borders");

            entity.HasIndex(e => e.Geom, "forestry_borders_geom_geom_idx").HasMethod("gist");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Geom)
                .HasColumnType("geometry(MultiLineString,32635)")
                .HasColumnName("geom");
        });

        modelBuilder.Entity<Garden>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("gardens_pkey");

            entity.ToTable("gardens", tb => tb.HasComment("Сады(Layout22)"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Category).HasColumnName("category");
            entity.Property(e => e.FertileTreeAmount).HasColumnName("fertile_tree_amount");
            entity.Property(e => e.LayingYear).HasColumnName("laying_year");
            entity.Property(e => e.RowSpacing)
                .HasPrecision(4, 2)
                .HasColumnName("row_spacing");
            entity.Property(e => e.SpacingInRow)
                .HasPrecision(4, 2)
                .HasColumnName("spacing_in_row");
            entity.Property(e => e.Species).HasColumnName("species");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");
            entity.Property(e => e.TreeAmount).HasColumnName("tree_amount");
            entity.Property(e => e.Yield).HasColumnName("yield");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.Gardens)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("gardens_subcompartment_characteristics_id_fkey");
        });

        modelBuilder.Entity<GrassPlant>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("grass_plants_pkey");

            entity.ToTable("grass_plants", tb => tb.HasComment("Травянистые растения, ягодники(Layout14)"));

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.AccountingCategory).HasColumnName("accounting_category");
            entity.Property(e => e.OrderNumber).HasColumnName("order_number");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.GrassPlants)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("grass_plants_subcompartment_characteristics_id_fkey");
        });

        modelBuilder.Entity<GrassPlantsType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("grass_plants_types_pkey");

            entity.ToTable("grass_plants_types", tb => tb.HasComment("Типы для \"Травянистые растения, ягодники\"(Layout14_dop)"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CoveragePercent).HasColumnName("coverage_percent");
            entity.Property(e => e.GrassPlantsId).HasColumnName("grass_plants_id");
            entity.Property(e => e.Type).HasColumnName("type");

            entity.HasOne(d => d.GrassPlants).WithMany(p => p.GrassPlantsTypes)
                .HasForeignKey(d => d.GrassPlantsId)
                .HasConstraintName("grass_plants_types_grass_plants_id_fkey");
        });

        modelBuilder.Entity<Hidroline>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("hidroline_pkey");

            entity.ToTable("hidroline");

            entity.HasIndex(e => e.Geom, "hidroline_geom_geom_idx").HasMethod("gist");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Classcode)
                .HasMaxLength(10)
                .HasColumnName("classcode");
            entity.Property(e => e.Geom)
                .HasColumnType("geometry(MultiLineString,32635)")
                .HasColumnName("geom");
            entity.Property(e => e.NumLch).HasColumnName("num_lch");
            entity.Property(e => e.Priority).HasColumnName("priority");
        });

        modelBuilder.Entity<Hidropoly>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("hidropoly_pkey");

            entity.ToTable("hidropoly");

            entity.HasIndex(e => e.Geom, "hidropoly_geom_geom_idx").HasMethod("gist");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Classcode)
                .HasMaxLength(10)
                .HasColumnName("classcode");
            entity.Property(e => e.Geom)
                .HasColumnType("geometry(Geometry,32635)")
                .HasColumnName("geom");
            entity.Property(e => e.Name)
                .HasMaxLength(40)
                .HasColumnName("name");
            entity.Property(e => e.NameCode)
                .HasMaxLength(40)
                .HasColumnName("name_code");
            entity.Property(e => e.Notice)
                .HasMaxLength(40)
                .HasColumnName("notice");
            entity.Property(e => e.NumLch).HasColumnName("num_lch");
            entity.Property(e => e.Width)
                .HasPrecision(5, 1)
                .HasColumnName("width");
        });

        modelBuilder.Entity<Hydromelioration>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("hydromelioration_pkey");

            entity.ToTable("hydromelioration", tb => tb.HasComment("Гидромелиорация(Layout29)"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Bonitet)
                .HasColumnType("character varying")
                .HasColumnName("bonitet");
            entity.Property(e => e.CommissioningYear).HasColumnName("commissioning_year");
            entity.Property(e => e.LandType).HasColumnName("land_type");
            entity.Property(e => e.NetworkType).HasColumnName("network_type");
            entity.Property(e => e.Species).HasColumnName("species");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.Hydromeliorations)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("hydromelioration_subcompartment_characteristics_id_fkey");
        });

        modelBuilder.Entity<LayerStyle>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("layer_styles_pkey");

            entity.ToTable("layer_styles");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.FGeometryColumn)
                .HasColumnType("character varying")
                .HasColumnName("f_geometry_column");
            entity.Property(e => e.FTableCatalog)
                .HasColumnType("character varying")
                .HasColumnName("f_table_catalog");
            entity.Property(e => e.FTableName)
                .HasColumnType("character varying")
                .HasColumnName("f_table_name");
            entity.Property(e => e.FTableSchema)
                .HasColumnType("character varying")
                .HasColumnName("f_table_schema");
            entity.Property(e => e.Owner)
                .HasMaxLength(63)
                .HasDefaultValueSql("\"current_user\"()")
                .HasColumnName("owner");
            entity.Property(e => e.Stylename).HasColumnName("stylename");
            entity.Property(e => e.Styleqml)
                .HasColumnType("xml")
                .HasColumnName("styleqml");
            entity.Property(e => e.Stylesld)
                .HasColumnType("xml")
                .HasColumnName("stylesld");
            entity.Property(e => e.Ui)
                .HasColumnType("xml")
                .HasColumnName("ui");
            entity.Property(e => e.UpdateTime)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("update_time");
            entity.Property(e => e.Useasdefault).HasColumnName("useasdefault");
        });

        modelBuilder.Entity<LinearExtentLand>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("linear_extent_lands_pkey");

            entity.ToTable("linear_extent_lands", tb => tb.HasComment("Земли линейного протяжения(Layout13)"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Condition).HasColumnName("condition");
            entity.Property(e => e.CoverageType).HasColumnName("coverage_type");
            entity.Property(e => e.Length)
                .HasPrecision(5, 2)
                .HasColumnName("length");
            entity.Property(e => e.LengthWithEvent)
                .HasPrecision(4, 2)
                .HasColumnName("length_with_event");
            entity.Property(e => e.OrderNumber).HasColumnName("order_number");
            entity.Property(e => e.Purpose).HasColumnName("purpose");
            entity.Property(e => e.RoadWidth)
                .HasPrecision(4, 2)
                .HasColumnName("road_width");
            entity.Property(e => e.Season).HasColumnName("season");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");
            entity.Property(e => e.Width)
                .HasPrecision(5, 2)
                .HasColumnName("width");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.LinearExtentLands)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("linear_extent_lands_subcompartment_characteristics_id_fkey");
        });

        modelBuilder.Entity<NonWoodRawMaterial>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("non_wood_raw_materials_pkey");

            entity.ToTable("non_wood_raw_materials", tb => tb.HasComment("Недревесное сырье(Layout16)"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Age).HasColumnName("age");
            entity.Property(e => e.Height)
                .HasPrecision(4, 2)
                .HasColumnName("height");
            entity.Property(e => e.MaterialGroup).HasColumnName("material_group");
            entity.Property(e => e.MeasureUnit).HasColumnName("measure_unit");
            entity.Property(e => e.OrderNumber).HasColumnName("order_number");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");
            entity.Property(e => e.WoodSpecies).HasColumnName("wood_species");
            entity.Property(e => e.Yield).HasColumnName("yield");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.NonWoodRawMaterials)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("non_wood_raw_materials_subcompartment_characteristics_id_fkey");
        });

        modelBuilder.Entity<OtherForestsSubcategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("other_forests_subcategories_pkey");

            entity.ToTable("other_forests_subcategories", tb => tb.HasComment("Другие подкатегории лесов(Layout35)"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.FirstArea)
                .HasPrecision(12, 6)
                .HasColumnName("first_area");
            entity.Property(e => e.FirstForestSubcategory).HasColumnName("first_forest_subcategory");
            entity.Property(e => e.SecondArea)
                .HasPrecision(12, 6)
                .HasColumnName("second_area");
            entity.Property(e => e.SecondForestSubcategory).HasColumnName("second_forest_subcategory");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");
            entity.Property(e => e.ThirdArea)
                .HasPrecision(12, 6)
                .HasColumnName("third_area");
            entity.Property(e => e.ThirdForestSubcategory).HasColumnName("third_forest_subcategory");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.OtherForestsSubcategories)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("other_forests_subcategories_subcompartment_characteristics_fkey");
        });

        modelBuilder.Entity<Plantation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("plantations_pkey");

            entity.ToTable("plantations", tb => tb.HasComment("Плантации(Layout25)"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Area)
                .HasPrecision(12, 6)
                .HasColumnName("area");
            entity.Property(e => e.LayingYear).HasColumnName("laying_year");
            entity.Property(e => e.Pl25).HasColumnName("pl25");
            entity.Property(e => e.Purpose).HasColumnName("purpose");
            entity.Property(e => e.RowSpacing)
                .HasPrecision(4, 2)
                .HasColumnName("row_spacing");
            entity.Property(e => e.SpacingInRow)
                .HasPrecision(4, 2)
                .HasColumnName("spacing_in_row");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");
            entity.Property(e => e.TreeAmount)
                .HasPrecision(4, 2)
                .HasColumnName("tree_amount");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.Plantations)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("plantations_subcompartment_characteristics_id_fkey");
        });

        modelBuilder.Entity<Pp>(entity =>
        {
            entity.HasKey(e => e.Pkey).HasName("pp_pkey");

            entity.ToTable("pp");

            entity.HasIndex(e => e.Geom, "pp_geom_geom_idx").HasMethod("gist");

            entity.Property(e => e.Pkey)
                .ValueGeneratedNever()
                .HasColumnName("pkey");
            entity.Property(e => e.Geom)
                .HasColumnType("geometry(Geometry,32635)")
                .HasColumnName("geom");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
        });

        modelBuilder.Entity<PreviousForestManagementDatum>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("previous_forest_management_data_pkey");

            entity.ToTable("previous_forest_management_data", tb => tb.HasComment("Данные предыдущего лесоустройства(Layout27)"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Area)
                .HasPrecision(12, 1)
                .HasColumnName("area");
            entity.Property(e => e.DesignedEconomicEvent).HasColumnName("designed_economic_event");
            entity.Property(e => e.DominantSpecies).HasColumnName("dominant_species");
            entity.Property(e => e.Fullness)
                .HasPrecision(12, 2)
                .HasColumnName("fullness");
            entity.Property(e => e.MainSpecies).HasColumnName("main_species");
            entity.Property(e => e.SoilCategory).HasColumnName("soil_category");
            entity.Property(e => e.StructureCoeff).HasColumnName("structure_coeff");
            entity.Property(e => e.Subcompartment).HasColumnName("subcompartment");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.PreviousForestManagementData)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("previous_forest_management_da_subcompartment_characteristi_fkey");
        });

        modelBuilder.Entity<RecreationalCharacteristic>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("recreational_characteristics_pkey");

            entity.ToTable("recreational_characteristics", tb => tb.HasComment("Рекреационная характеристика(Layout21)"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AestheticGrade).HasColumnName("aesthetic_grade");
            entity.Property(e => e.DigressionStage).HasColumnName("digression_stage");
            entity.Property(e => e.LandscapeType).HasColumnName("landscape_type");
            entity.Property(e => e.Passability).HasColumnName("passability");
            entity.Property(e => e.SanitaryGrade).HasColumnName("sanitary_grade");
            entity.Property(e => e.SmallArchitForms).HasColumnName("small_archit_forms");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.RecreationalCharacteristics)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("recreational_characteristics_subcompartment_characteristic_fkey");
        });

        modelBuilder.Entity<RedBookPlantsAnimal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("red_book_plants_animals_pkey");

            entity.ToTable("red_book_plants_animals", tb => tb.HasComment("Растения и животные, занесенные в Красную книгу(Layout30)"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.EighthFeature).HasColumnName("eighth_feature");
            entity.Property(e => e.FifthFeature).HasColumnName("fifth_feature");
            entity.Property(e => e.FirstFeature).HasColumnName("first_feature");
            entity.Property(e => e.FourthFeature).HasColumnName("fourth_feature");
            entity.Property(e => e.OrderNumber).HasColumnName("order_number");
            entity.Property(e => e.SecondFeature).HasColumnName("second_feature");
            entity.Property(e => e.SeventhFeature).HasColumnName("seventh_feature");
            entity.Property(e => e.SixthFeature).HasColumnName("sixth_feature");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");
            entity.Property(e => e.ThirdFeature).HasColumnName("third_feature");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.RedBookPlantsAnimals)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("red_book_plants_animals_subcompartment_characteristics_id_fkey");
        });

        modelBuilder.Entity<Road>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roads_pkey");

            entity.ToTable("roads");

            entity.HasIndex(e => e.Geom, "roads_geom_geom_idx").HasMethod("gist");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Classcode)
                .HasMaxLength(10)
                .HasColumnName("classcode");
            entity.Property(e => e.Geom)
                .HasColumnType("geometry(MultiLineString,32635)")
                .HasColumnName("geom");
            entity.Property(e => e.NumLch).HasColumnName("num_lch");
            entity.Property(e => e.Priority).HasColumnName("priority");
        });

        modelBuilder.Entity<SelectionFeature>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("selection_features_pkey");

            entity.ToTable("selection_features", tb => tb.HasComment("Особенности выдела(Layout23)"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.EighthFeature).HasColumnName("eighth_feature");
            entity.Property(e => e.FifthFeature).HasColumnName("fifth_feature");
            entity.Property(e => e.FirstFeature).HasColumnName("first_feature");
            entity.Property(e => e.FourthFeature).HasColumnName("fourth_feature");
            entity.Property(e => e.SecondFeature).HasColumnName("second_feature");
            entity.Property(e => e.SeventhFeature).HasColumnName("seventh_feature");
            entity.Property(e => e.SixthFeature).HasColumnName("sixth_feature");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");
            entity.Property(e => e.ThirdFeature).HasColumnName("third_feature");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.SelectionFeatures)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("selection_features_subcompartment_characteristics_id_fkey");
        });

        modelBuilder.Entity<SelectionGrade>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("selection_grades_pkey");

            entity.ToTable("selection_grades", tb => tb.HasComment("Селекционная оценка(Layout26)"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.SelectionGrade1).HasColumnName("selection_grade");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.SelectionGrades)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("selection_grades_subcompartment_characteristics_id_fkey");
        });

        modelBuilder.Entity<Settlement>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("settlements_pkey");

            entity.ToTable("settlements");

            entity.HasIndex(e => e.Geom, "settlements_geom_geom_idx").HasMethod("gist");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Classcode)
                .HasMaxLength(10)
                .HasColumnName("classcode");
            entity.Property(e => e.Geom)
                .HasColumnType("geometry(Geometry,32635)")
                .HasColumnName("geom");
            entity.Property(e => e.Name)
                .HasMaxLength(40)
                .HasColumnName("name");
            entity.Property(e => e.NameCode)
                .HasMaxLength(40)
                .HasColumnName("name_code");
            entity.Property(e => e.Notice)
                .HasMaxLength(40)
                .HasColumnName("notice");
            entity.Property(e => e.NumLch).HasColumnName("num_lch");
        });

        modelBuilder.Entity<Subcompartment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("subcompartments_pkey");

            entity.ToTable("subcompartments");

            entity.HasIndex(e => e.Geom, "subcompartments_geom_geom_idx").HasMethod("gist");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Area)
                .HasPrecision(12, 1)
                .HasColumnName("area");
            entity.Property(e => e.Areadoc)
                .HasPrecision(12, 1)
                .HasColumnName("areadoc");
            entity.Property(e => e.Classcode)
                .HasMaxLength(10)
                .HasColumnName("classcode");
            entity.Property(e => e.CodeLh)
                .HasMaxLength(10)
                .HasColumnName("code_lh");
            entity.Property(e => e.Delta)
                .HasPrecision(12, 1)
                .HasColumnName("delta");
            entity.Property(e => e.Forestcode).HasColumnName("forestcode");
            entity.Property(e => e.Geom)
                .HasColumnType("geometry(Geometry,32635)")
                .HasColumnName("geom");
            entity.Property(e => e.Identity)
                .HasMaxLength(20)
                .HasColumnName("identity");
            entity.Property(e => e.Name)
                .HasMaxLength(40)
                .HasColumnName("name");
            entity.Property(e => e.NameCode)
                .HasMaxLength(40)
                .HasColumnName("name_code");
            entity.Property(e => e.Notice)
                .HasMaxLength(40)
                .HasColumnName("notice");
            entity.Property(e => e.NumKv).HasColumnName("num_kv");
            entity.Property(e => e.NumLch).HasColumnName("num_lch");
            entity.Property(e => e.NumLhz)
                .HasPrecision(10)
                .HasColumnName("num_lhz");
            entity.Property(e => e.NumSubVd).HasColumnName("num_sub_vd");
            entity.Property(e => e.NumVd).HasColumnName("num_vd");
        });

        modelBuilder.Entity<SubcompartmentCharacteristics>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("subcompartment_characteristics_pkey");

            entity.ToTable("subcompartment_characteristics", tb => tb.HasComment("Характеристика таксационного выдела(Layout1)"));

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.AdminRegion).HasColumnName("admin_region");
            entity.Property(e => e.AgeClass).HasColumnName("age_class");
            entity.Property(e => e.AgeGroup).HasColumnName("age_group");
            entity.Property(e => e.Bonitet)
                .HasColumnType("character varying")
                .HasColumnName("bonitet");
            entity.Property(e => e.ClutterStock).HasColumnName("clutter_stock");
            entity.Property(e => e.Compartment).HasColumnName("compartment");
            entity.Property(e => e.CuttingAgeCode).HasColumnName("cutting_age_code");
            entity.Property(e => e.CuttingPercent).HasColumnName("cutting_percent");
            entity.Property(e => e.CuttingType).HasColumnName("cutting_type");
            entity.Property(e => e.CuttingYear).HasColumnName("cutting_year");
            entity.Property(e => e.DeadwoodStock).HasColumnName("deadwood_stock");
            entity.Property(e => e.DominantSpecies).HasColumnName("dominant_species");
            entity.Property(e => e.EconomicSection).HasColumnName("economic_section");
            entity.Property(e => e.Erosion).HasColumnName("erosion");
            entity.Property(e => e.Ex).HasColumnName("ex");
            entity.Property(e => e.Exposition)
                .HasMaxLength(150)
                .HasColumnName("exposition");
            entity.Property(e => e.Firma).HasColumnName("firma");
            entity.Property(e => e.FirstCalcTechCardNumber).HasColumnName("first_calc_tech_card_number");
            entity.Property(e => e.FirstEconomicEvent).HasColumnName("first_economic_event");
            entity.Property(e => e.ForestGrowingCondType)
                .HasColumnType("character varying")
                .HasColumnName("forest_growing_cond_type");
            entity.Property(e => e.ForestType)
                .HasColumnType("character varying")
                .HasColumnName("forest_type");
            entity.Property(e => e.FunctionalZone).HasColumnName("functional_zone");
            entity.Property(e => e.LandType).HasColumnName("land_type");
            entity.Property(e => e.Level).HasColumnName("level");
            entity.Property(e => e.Lflag).HasColumnName("lflag");
            entity.Property(e => e.LiquidStock).HasColumnName("liquid_stock");
            entity.Property(e => e.PineAmount).HasColumnName("pine_amount");
            entity.Property(e => e.ProtectionAreas).HasColumnName("protection_areas");
            entity.Property(e => e.ProtectionCategory).HasColumnName("protection_category");
            entity.Property(e => e.RadioactiveZone).HasColumnName("radioactive_zone");
            entity.Property(e => e.Relief).HasColumnName("relief");
            entity.Property(e => e.Restrictions).HasColumnName("restrictions");
            entity.Property(e => e.SecondCalcTechCardNumber).HasColumnName("second_calc_tech_card_number");
            entity.Property(e => e.SecondEconomicEvent).HasColumnName("second_economic_event");
            entity.Property(e => e.SoilTypologicalGroups).HasColumnName("soil_typological_groups");
            entity.Property(e => e.SpecialProtectedAreas).HasColumnName("special_protected_areas");
            entity.Property(e => e.Steepness).HasColumnName("steepness");
            entity.Property(e => e.StumpAmount).HasColumnName("stump_amount");
            entity.Property(e => e.StumpDiameter).HasColumnName("stump_diameter");
            entity.Property(e => e.Subcompartment).HasColumnName("subcompartment");
            entity.Property(e => e.SubcompartmentArea).HasColumnName("subcompartment_area");
            entity.Property(e => e.SubcompartmentPart).HasColumnName("subcompartment_part");
            entity.Property(e => e.SubcompartmentStock).HasColumnName("subcompartment_stock");
            entity.Property(e => e.TargetSpecies).HasColumnName("target_species");
            entity.Property(e => e.TaxationYear).HasColumnName("taxation_year");
            entity.Property(e => e.ThirdCalcTechCardNumber).HasColumnName("third_calc_tech_card_number");
            entity.Property(e => e.ThirdEconomicEvent).HasColumnName("third_economic_event");
            entity.Property(e => e.UnusedSecondLayerSign).HasColumnName("unused_second_layer_sign");
            entity.Property(e => e.UpdatingYear).HasColumnName("updating_year");
        });

        modelBuilder.Entity<Swamp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("swamps_pkey");

            entity.ToTable("swamps", tb => tb.HasComment("Болота(Layout19)"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.OvergrowthPercent).HasColumnName("overgrowth_percent");
            entity.Property(e => e.PeatLayerCap).HasColumnName("peat_layer_cap");
            entity.Property(e => e.Species).HasColumnName("species");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");
            entity.Property(e => e.Type).HasColumnName("type");
            entity.Property(e => e.Vegetation).HasColumnName("vegetation");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.Swamps)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("swamps_subcompartment_characteristics_id_fkey");
        });

        modelBuilder.Entity<Tapping>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tapping_pkey");

            entity.ToTable("tapping", tb => tb.HasComment("Подсочка(Layout18)"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ActualEndYear).HasColumnName("actual_end_year");
            entity.Property(e => e.BadConditionReason).HasColumnName("bad_condition_reason");
            entity.Property(e => e.Condition).HasColumnName("condition");
            entity.Property(e => e.EndYear).HasColumnName("end_year");
            entity.Property(e => e.StartYear).HasColumnName("start_year");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");
            entity.Property(e => e.TechnViolation).HasColumnName("techn_violation");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.Tappings)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("tapping_subcompartment_characteristics_id_fkey");
        });

        modelBuilder.Entity<TaxationCharacteristic>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("taxation_characteristics_pkey");

            entity.ToTable("taxation_characteristics", tb => tb.HasComment("Таксационная характеристика(Layout10)"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Age).HasColumnName("age");
            entity.Property(e => e.AreaCutSum).HasColumnName("area_cut_sum");
            entity.Property(e => e.Diameter).HasColumnName("diameter");
            entity.Property(e => e.Fullness)
                .HasPrecision(12, 2)
                .HasColumnName("fullness");
            entity.Property(e => e.Height).HasColumnName("height");
            entity.Property(e => e.Layer).HasColumnName("layer");
            entity.Property(e => e.LayerStock).HasColumnName("layer_stock");
            entity.Property(e => e.MarketClass).HasColumnName("market_class");
            entity.Property(e => e.OrderNumber).HasColumnName("order_number");
            entity.Property(e => e.Origin).HasColumnName("origin");
            entity.Property(e => e.StructureCoeff).HasColumnName("structure_coeff");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");
            entity.Property(e => e.WoodSpecies).HasColumnName("wood_species");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.TaxationCharacteristics)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("taxation_characteristics_subcompartment_characteristics_id_fkey");
        });

        modelBuilder.Entity<TaxationThematicMap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("taxation_thematic_maps_pkey");

            entity.ToTable("taxation_thematic_maps");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Fullness)
                .HasPrecision(12, 2)
                .HasColumnName("fullness");
            entity.Property(e => e.LayerStock).HasColumnName("layer_stock");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.TaxationThematicMaps)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("taxation_thematic_maps_subcompartment_characteristics_id_fkey");
        });

        modelBuilder.Entity<Tree>(entity =>
        {
            entity.HasKey(e => e.IdEnum).HasName("trees_pkey");

            entity.ToTable("trees");

            entity.Property(e => e.IdEnum).HasColumnName("id_enum");
            entity.Property(e => e.AreaUuid).HasColumnName("area_uuid");
            entity.Property(e => e.CodeSpecies).HasColumnName("code_species");
            entity.Property(e => e.Dmr).HasColumnName("dmr");
            entity.Property(e => e.NumFuel).HasColumnName("num_fuel");
            entity.Property(e => e.NumInd).HasColumnName("num_ind");
        });

        modelBuilder.Entity<TreesNotCutting>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("trees_not_cutting");

            entity.HasIndex(e => e.AreaUuid, "trees_not_cutting_area_uuid_idx");

            entity.Property(e => e.AreaUuid).HasColumnName("area_uuid");
            entity.Property(e => e.CodeSpecies).HasColumnName("code_species");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.SeedCount).HasColumnName("seed_count");
            entity.Property(e => e.SeedDmr).HasColumnName("seed_dmr");
            entity.Property(e => e.SeedNumber)
                .HasColumnType("character varying")
                .HasColumnName("seed_number");
            entity.Property(e => e.SeedTypeCode).HasColumnName("seed_type_code");
        });

        modelBuilder.Entity<TreesTrfHeight>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("trees_trf_height_pk");

            entity.ToTable("trees_trf_height");

            entity.HasIndex(e => e.AreaUuid, "trees_trf_height_area_uuid_idx");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.AreaUuid).HasColumnName("area_uuid");
            entity.Property(e => e.CodeSpecies).HasColumnName("code_species");
            entity.Property(e => e.CodeTrfHeight).HasColumnName("code_trf_height");
        });

        modelBuilder.Entity<Undergrowth>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("undergrowth_pkey");

            entity.ToTable("undergrowth", tb => tb.HasComment("Подрост(Layout31)"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Age).HasColumnName("age");
            entity.Property(e => e.Amount)
                .HasPrecision(6, 2)
                .HasColumnName("amount");
            entity.Property(e => e.FirstCoefficient).HasColumnName("first_coefficient");
            entity.Property(e => e.FirstSpecies).HasColumnName("first_species");
            entity.Property(e => e.Height)
                .HasPrecision(6, 2)
                .HasColumnName("height");
            entity.Property(e => e.SecondCoefficient).HasColumnName("second_coefficient");
            entity.Property(e => e.SecondSpecies).HasColumnName("second_species");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");
            entity.Property(e => e.ThirdCoefficient).HasColumnName("third_coefficient");
            entity.Property(e => e.ThirdSpecies).HasColumnName("third_species");
            entity.Property(e => e.UndergrowthGrade).HasColumnName("undergrowth_grade");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.Undergrowths)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("undergrowth_subcompartment_characteristics_id_fkey");
        });

        modelBuilder.Entity<Underwood>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("underwood_pkey");

            entity.ToTable("underwood", tb => tb.HasComment("Подлесок(Layout32)"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DensityDegree).HasColumnName("density_degree");
            entity.Property(e => e.FirstSpecies).HasColumnName("first_species");
            entity.Property(e => e.SecondSpecies).HasColumnName("second_species");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");
            entity.Property(e => e.ThirdSpecies).HasColumnName("third_species");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.Underwoods)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("underwood_subcompartment_characteristics_id_fkey");
        });

        modelBuilder.Entity<Voz>(entity =>
        {
            entity.HasKey(e => e.Pkey).HasName("voz_pkey");

            entity.ToTable("voz");

            entity.HasIndex(e => e.Geom, "voz_geom_geom_idx").HasMethod("gist");

            entity.Property(e => e.Pkey)
                .ValueGeneratedNever()
                .HasColumnName("pkey");
            entity.Property(e => e.Geom)
                .HasColumnType("geometry(Geometry,32635)")
                .HasColumnName("geom");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
        });

        modelBuilder.Entity<WoodLoss>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("wood_losses_pkey");

            entity.ToTable("wood_losses", tb => tb.HasComment("Потери древесины(Layout20)"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AbandWoodPlace).HasColumnName("aband_wood_place");
            entity.Property(e => e.BusinessStock).HasColumnName("business_stock");
            entity.Property(e => e.Category).HasColumnName("category");
            entity.Property(e => e.LiquidStock).HasColumnName("liquid_stock");
            entity.Property(e => e.LossesArea)
                .HasPrecision(4, 2)
                .HasColumnName("losses_area");
            entity.Property(e => e.OrderNumber).HasColumnName("order_number");
            entity.Property(e => e.SmallWoodVolume)
                .HasPrecision(4, 2)
                .HasColumnName("small_wood_volume");
            entity.Property(e => e.Species).HasColumnName("species");
            entity.Property(e => e.Stock).HasColumnName("stock");
            entity.Property(e => e.SubcompartmentCharacteristicsId).HasColumnName("subcompartment_characteristics_id");

            entity.HasOne(d => d.SubcompartmentCharacteristics).WithMany(p => p.WoodLosses)
                .HasForeignKey(d => d.SubcompartmentCharacteristicsId)
                .HasConstraintName("wood_losses_subcompartment_characteristics_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
