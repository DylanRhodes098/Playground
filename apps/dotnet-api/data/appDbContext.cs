modelBuilder.Entity<Todo>(e =>
{
    e.ToTable("todos");                  
    e.Property(p => p.Title)            
        .HasMaxLength(255)
        .IsRequired();
    e.HasIndex(p => p.Done);             
});