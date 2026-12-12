namespace ReagenBack.Core.Models;

public class Laboratory : NamedOption;

public class LaboratoryCreateDto : NamedOptionCreateDto;

public class LaboratoryReadDto : NamedOptionReadDto;

public class LaboratoryMapper
    : NamedOptionMapper<Laboratory, LaboratoryCreateDto, LaboratoryReadDto>;
