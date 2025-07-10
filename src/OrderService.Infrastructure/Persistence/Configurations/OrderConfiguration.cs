using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderService.Domain.Entities;

namespace OrderService.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuração da entidade Order no contexto do Entity Framework Core.
/// Define o mapeamento da entidade Order, incluindo suas propriedades, relacionamentos e componentes "possuídos".
/// </summary>
public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
  public void Configure(EntityTypeBuilder<Order> builder)
  {
    builder.ToTable("Orders");
    builder.HasKey(o => o.Id);
    builder.Ignore(o => o.TotalAmount);

    // Configura o ShippingAddress como um componente "possuído" (owned) da entidade Order.
    // O EF Core irá mapear as propriedades do Value Object para colunas na tabela Orders.
    builder.OwnsOne(o => o.ShippingAddress, addressBuilder =>
    {
      addressBuilder.Property(a => a.Street).HasColumnName("ShippingStreet").HasMaxLength(200);
      addressBuilder.Property(a => a.City).HasColumnName("ShippingCity").HasMaxLength(100);
      addressBuilder.Property(a => a.State).HasColumnName("ShippingState").HasMaxLength(100);
      addressBuilder.Property(a => a.ZipCode).HasColumnName("ShippingZipCode").HasMaxLength(20);
      addressBuilder.Property(a => a.Country).HasColumnName("ShippingCountry").HasMaxLength(100);
    });

    builder.OwnsMany(o => o.Items, oi =>
    {
      oi.ToTable("OrderItems");
      oi.HasKey(i => i.Id);
      oi.WithOwner().HasForeignKey(i => i.OrderId);
      oi.Property<Guid>("Id");
      oi.Property(i => i.Price).HasColumnType("decimal(18,2)");
    });
  }
}