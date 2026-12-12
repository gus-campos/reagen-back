namespace ReagenBack.Core.Models;

public class Supplier : NamedOption;

public class SupplierCreateDto : NamedOptionCreateDto;

public class SupplierReadDto : NamedOptionReadDto;

public class SupplierMapper : NamedOptionMapper<Supplier, SupplierCreateDto, SupplierReadDto>;
