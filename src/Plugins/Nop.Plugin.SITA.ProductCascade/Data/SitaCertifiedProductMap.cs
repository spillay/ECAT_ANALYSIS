using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nop.Plugin.SITA.ProductCascade.Domain;

namespace Nop.Plugin.SITA.ProductCascade.Data
{
	public class SitaCertifiedProductMap : IEntityTypeConfiguration<SitaCertifiedProduct>
	{
		public void Configure(EntityTypeBuilder<SitaCertifiedProduct> builder)
		{
			builder.ToTable("sitacertifiedproduct");
			builder.HasKey(x => x.Id);

			builder.Property(x => x.Cert_No).HasMaxLength(100);
			builder.Property(x => x.Domain).HasMaxLength(255);
			builder.Property(x => x.Brand).HasMaxLength(255);
			builder.Property(x => x.Item).HasMaxLength(255);
			builder.Property(x => x.Product).HasMaxLength(255);
			builder.Property(x => x.Expiry);
		}
	}
}
