namespace ReagenBack.Core.Models;

public class ControlAgency : NamedOption;

public class ControlAgencyCreateDto : NamedOptionCreateDto;

public class ControlAgencyReadDto : NamedOptionReadDto;

public class ControlAgencyMapper
    : NamedOptionMapper<ControlAgency, ControlAgencyCreateDto, ControlAgencyReadDto>;
