using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace API_VENDEDOR.Model;

public partial class DbGaragemCarsContext : DbContext
{
    public DbGaragemCarsContext()
    {
    }

    public DbGaragemCarsContext(DbContextOptions<DbGaragemCarsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TbCliente> TbClientes { get; set; }

    public virtual DbSet<TbCor> TbCors { get; set; }

    public virtual DbSet<TbGaragem> TbGaragems { get; set; }

    public virtual DbSet<TbMarca> TbMarcas { get; set; }

    public virtual DbSet<TbModelo> TbModelos { get; set; }

    public virtual DbSet<TbVeiculo> TbVeiculos { get; set; }

    public virtual DbSet<TbVenda> TbVendas { get; set; }

    public virtual DbSet<TbVendedor> TbVendedors { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var connectionString = config.GetConnectionString("DefaultConnection");

            optionsBuilder.UseSqlServer(connectionString);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TbCliente>(entity =>
        {
            entity.HasKey(e => e.IdCliente);

            entity.ToTable("tb_cliente");

            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.CpfCliente)
                .HasMaxLength(11)
                .IsUnicode(false)
                .HasColumnName("cpf_cliente");
            entity.Property(e => e.EmailCliente)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email_cliente");
            entity.Property(e => e.EnderecoCliente)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("endereco_cliente");
            entity.Property(e => e.IdVendedor).HasColumnName("id_vendedor");
            entity.Property(e => e.NomeCliente)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nome_cliente");
            entity.Property(e => e.ObsCliente)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("obs_cliente");
            entity.Property(e => e.TelefoneCliente)
                .HasMaxLength(11)
                .IsUnicode(false)
                .HasColumnName("telefone_cliente");

            entity.HasOne(d => d.IdVendedorNavigation).WithMany(p => p.TbClientes)
                .HasForeignKey(d => d.IdVendedor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_cliente_tb_vendedor");
        });

        modelBuilder.Entity<TbCor>(entity =>
        {
            entity.HasKey(e => e.IdCor);

            entity.ToTable("tb_cor");

            entity.Property(e => e.IdCor).HasColumnName("id_cor");
            entity.Property(e => e.IdGaragem).HasColumnName("id_garagem");
            entity.Property(e => e.NomeCor)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("nome_cor");

            entity.HasOne(d => d.IdGaragemNavigation).WithMany(p => p.TbCors)
                .HasForeignKey(d => d.IdGaragem)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_cor_tb_garagem");
        });

        modelBuilder.Entity<TbGaragem>(entity =>
        {
            entity.HasKey(e => e.IdGaragem);

            entity.ToTable("tb_garagem");

            entity.Property(e => e.IdGaragem).HasColumnName("id_garagem");
            entity.Property(e => e.EmailGaragem)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email_garagem");
            entity.Property(e => e.NomeGaragem)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nome_garagem");
            entity.Property(e => e.SenhaGaragem)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("senha_garagem");
            entity.Property(e => e.StatusGaragem).HasColumnName("status_garagem");
            entity.Property(e => e.TelGaragem)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("tel_garagem");
        });

        modelBuilder.Entity<TbMarca>(entity =>
        {
            entity.HasKey(e => e.IdMarca);

            entity.ToTable("tb_marca");

            entity.Property(e => e.IdMarca).HasColumnName("id_marca");
            entity.Property(e => e.IdGaragem).HasColumnName("id_garagem");
            entity.Property(e => e.NomeMarca)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("nome_marca");

            entity.HasOne(d => d.IdGaragemNavigation).WithMany(p => p.TbMarcas)
                .HasForeignKey(d => d.IdGaragem)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_marca_tb_garagem");
        });

        modelBuilder.Entity<TbModelo>(entity =>
        {
            entity.HasKey(e => e.IdModelo);

            entity.ToTable("tb_modelo");

            entity.Property(e => e.IdModelo).HasColumnName("id_modelo");
            entity.Property(e => e.IdGaragem).HasColumnName("id_garagem");
            entity.Property(e => e.IdMarca).HasColumnName("id_marca");
            entity.Property(e => e.NomeModelo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("nome_modelo");

            entity.HasOne(d => d.IdGaragemNavigation).WithMany(p => p.TbModelos)
                .HasForeignKey(d => d.IdGaragem)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_modelo_tb_garagem");

            entity.HasOne(d => d.IdMarcaNavigation).WithMany(p => p.TbModelos)
                .HasForeignKey(d => d.IdMarca)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_modelo_tb_marca");
        });

        modelBuilder.Entity<TbVeiculo>(entity =>
        {
            entity.HasKey(e => e.IdVeiculo);

            entity.ToTable("tb_veiculos");

            entity.Property(e => e.IdVeiculo).HasColumnName("id_veiculo");
            entity.Property(e => e.AnomodeloVeiculo)
                .HasMaxLength(9)
                .IsUnicode(false)
                .HasColumnName("anomodelo_veiculo");
            entity.Property(e => e.CambioVeiculo)
                .HasComment("0-manual 1-automático")
                .HasColumnName("cambio_veiculo");
            entity.Property(e => e.CombustivelVeiculo)
                .HasComment("0- gasolina 1-flex 2 diesel")
                .HasColumnName("combustivel_veiculo");
            entity.Property(e => e.DirecaoVeiculo)
                .HasComment("0 - Manual\r\n1 - Hidráulica\r\n2 - Elétrica")
                .HasColumnName("direcao_veiculo");
            entity.Property(e => e.IdCor).HasColumnName("id_cor");
            entity.Property(e => e.IdGaragem).HasColumnName("id_garagem");
            entity.Property(e => e.IdModelo).HasColumnName("id_modelo");
            entity.Property(e => e.KmVeiculo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("km_veiculo");
            entity.Property(e => e.MotorVeiculo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("0-1.0 1-2 2-1.4")
                .HasColumnName("motor_veiculo");
            entity.Property(e => e.ObsVeiculo)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("obs_veiculo");
            entity.Property(e => e.PlacaVeiculo)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("placa_veiculo");
            entity.Property(e => e.SituacaoVeiculo)
                .HasComment("")
                .HasColumnName("situacao_veiculo");
            entity.Property(e => e.ValorcompraVeiculo)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("valorcompra_veiculo");
            entity.Property(e => e.ValorvendaVeiculo)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("valorvenda_veiculo");

            entity.HasOne(d => d.IdCorNavigation).WithMany(p => p.TbVeiculos)
                .HasForeignKey(d => d.IdCor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_veiculos_tb_cor");

            entity.HasOne(d => d.IdGaragemNavigation).WithMany(p => p.TbVeiculos)
                .HasForeignKey(d => d.IdGaragem)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_veiculos_tb_garagem");

            entity.HasOne(d => d.IdModeloNavigation).WithMany(p => p.TbVeiculos)
                .HasForeignKey(d => d.IdModelo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_veiculos_tb_modelo");
        });

        modelBuilder.Entity<TbVenda>(entity =>
        {
            entity.HasKey(e => e.IdVenda);

            entity.ToTable("tb_vendas");

            entity.Property(e => e.IdVenda).HasColumnName("id_venda");
            entity.Property(e => e.DataVenda).HasColumnName("data_venda");
            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.IdVeiculo).HasColumnName("id_veiculo");
            entity.Property(e => e.IdVendedor).HasColumnName("id_vendedor");
            entity.Property(e => e.ObsVenda)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("obs_venda");
            entity.Property(e => e.PgtoVenda)
                .HasComment("1- PIX\r\n2-  Cartão  Crédito\r\n3- Cartão Débito\r\n4- Boleto\r\n5- Cheque\r\n6- Financiamento")
                .HasColumnName("pgto_venda");
            entity.Property(e => e.ValorVenda)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("valor_venda");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.TbVenda)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_vendas_tb_cliente");

            entity.HasOne(d => d.IdVeiculoNavigation).WithMany(p => p.TbVenda)
                .HasForeignKey(d => d.IdVeiculo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_vendas_tb_veiculos");

            entity.HasOne(d => d.IdVendedorNavigation).WithMany(p => p.TbVenda)
                .HasForeignKey(d => d.IdVendedor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_vendas_tb_vendedor");
        });

        modelBuilder.Entity<TbVendedor>(entity =>
        {
            entity.HasKey(e => e.IdVendedor);

            entity.ToTable("tb_vendedor");

            entity.Property(e => e.IdVendedor).HasColumnName("id_vendedor");
            entity.Property(e => e.EmailVendedor)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email_vendedor");
            entity.Property(e => e.EnderecoVendedor)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("endereco_vendedor");
            entity.Property(e => e.IdGaragem).HasColumnName("id_garagem");
            entity.Property(e => e.NomeVendedor)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nome_vendedor");
            entity.Property(e => e.SenhaVendedor)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("senha_vendedor");
            entity.Property(e => e.StatusVendedor).HasColumnName("status_vendedor");
            entity.Property(e => e.TelefoneVendedor)
                .HasMaxLength(11)
                .IsUnicode(false)
                .HasColumnName("telefone_vendedor");

            entity.HasOne(d => d.IdGaragemNavigation).WithMany(p => p.TbVendedors)
                .HasForeignKey(d => d.IdGaragem)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_vendedor_tb_garagem");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
