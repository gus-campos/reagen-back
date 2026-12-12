namespace ReagenBack.Core.Models;

public class FundingSource : NamedOption;

public class FundingSourceCreateDto : NamedOptionCreateDto;

public class FundingSourceReadDto : NamedOptionReadDto;

public class FundingSourceMapper
    : NamedOptionMapper<FundingSource, FundingSourceCreateDto, FundingSourceReadDto>;
