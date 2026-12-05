using System.Net;
using System.Security.Policy;

namespace AuthenticationAndAuthorization.AppModel
{
    public class Individual_Profile
    {
        public string QrCode { get; set; }
        public string Version { get; set; }
        public string ResourceUri { get; set; }
        public string ResourceId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string IsDeleted { get; set; }
        public DeletionReason DeletionReason { get; set; }
        public List<Alias> Aliases { get; set; }
        public List<Address> Addresses { get; set; }
        public List<string> ProfileImages { get; set; }
        public List<Note> Notes { get; set; }
        public List<ContactEntry> ContactEntries { get; set; }
        public List<string> BusinessTypes { get; set; }
        public List<string> Activities { get; set; }
        public List<Identifier> Identifiers { get; set; }
        public List<Evidence> Evidences { get; set; }
        public SanEntries SanEntries { get; set; }
        public List<RelEntry> RelEntries { get; set; }
        public List<RreEntry> RreEntries { get; set; }
        public List<PoiEntry> PoiEntries { get; set; }
        public List<InsEntry> InsEntries { get; set; }
        public List<IndividualLink> IndividualLinks { get; set; }
        public List<BusinessLink> BusinessLinks { get; set; }
        public List<GriEntry> GriEntries { get; set; }
        public SoeEntry SoeEntry { get; set; }
        public List<string> Datasets { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string IsDeceased { get; set; }
        public List<string> DatesOfBirthIso { get; set; }
        public List<string> DatesOfDeathIso { get; set; }
        public List<string> NationalitiesIsoCodes { get; set; }
        public List<DdEntry> DdEntries { get; set; }
        public PepEntries PepEntries { get; set; }
        public List<PepByAssociationEntry> PepByAssociationEntries { get; set; }
    }
    public class SanEntries
    {
        public List<SanEntry> Current { get; set; }
        public List<SanEntry> Former { get; set; }
    }

    public class BusinessLink
    {
        public string QrCode { get; set; }
        public string Name { get; set; }
        public string ResourceUri { get; set; }
        public string ResourceId { get; set; }
        public string Relationship { get; set; }
        public string OwnershipPercentage { get; set; }
        public List<string> Datasets { get; set; }
        public List<IndividualLink> IndividualLinks { get; set; }
    }

    public class IndividualLink
    {
        public string QrCode { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Relationship { get; set; }
        public string OwnershipPercentage { get; set; }
        public string ResourceUri { get; set; }
        public string ResourceId { get; set; }
        public List<string> Datasets { get; set; }
    }

    public class GriEntry
    {
        public string EvidenceId { get; set; }
        public string Title { get; set; }
        public string Summary { get; set; }
        public string Keywords { get; set; }
    }

    public class Period
    {
        public string Days { get; set; }
        public string Years { get; set; }
        public string Months { get; set; }
    }

    public class DdEntry
    {
        public string CaseReference { get; set; }
        public string Reason { get; set; }
        public string Conduct { get; set; }
        public string DateFromIso { get; set; }
        public string DateToIso { get; set; }
        public List<string> EvidenceIds { get; set; }
    }

    public class DeletionReason
    {
        public string Reason { get; set; }
        public string OtherReason { get; set; }
    }

    public class Alias
    {
        public string Aliass { get; set; }
        public string Type { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
    }

    public class Address
    {
        public string AddressType { get; set; }
        public string Line1 { get; set; }
        public string Line2 { get; set; }
        public string Postcode { get; set; }
        public string City { get; set; }
        public string County { get; set; }
        public string CountyAbbrev { get; set; }
        public string CountryIsoCode { get; set; }
    }

    public class Note
    {
        public string Value { get; set; }
    }

    public class ContactEntry
    {
        public string Category { get; set; }
        public string Value { get; set; }
    }

    public class Identifier
    {
        public string Category { get; set; }
        public string Value { get; set; }
    }

    public class Evidence
    {
        public List<string> Datasets { get; set; }
        public string EvidenceId { get; set; }
        public string OriginalUrl { get; set; }
        public string IsCopyrighted { get; set; }
        public string Title { get; set; }
        public string Credibility { get; set; }
        public string Language { get; set; }
        public string Summary { get; set; }
        public string Keywords { get; set; }
        public string CaptureDateIso { get; set; }
        public string PublicationDateIso { get; set; }
        public string AssetUrl { get; set; }
    }

    public class Regime
    {
        public string Body { get; set; }
        public string Name { get; set; }
        public string Origin { get; set; }
        public List<string> Types { get; set; }
    }

    public class EventInfo
    {
        public string Type { get; set; }
        public string CurrencyCode { get; set; }
        public string Amount { get; set; }
        public Period Period { get; set; }
        public string DateIso { get; set; }
        public List<string> EvidenceIds { get; set; }
    }

    public class PepEntries
    {
        public string PepTier { get; set; }
        public List<PepEntry> Current { get; set; }
        public List<PepEntry> Former { get; set; }
    }

    public class PepEntry
    {
        public string CountryIsoCode { get; set; }
        public string Segment { get; set; }
        public string Position { get; set; }
        public string DateFromIso { get; set; }
        public string DateToIso { get; set; }
        public List<string> EvidenceIds { get; set; }
    }

    public class PepByAssociationEntry
    {
        public string QrCode { get; set; }
        public string ResourceUri { get; set; }
        public string ResourceId { get; set; }
        public List<string> EvidenceIds { get; set; }
    }

    public class SanEntry
    {
        public string SanctionId { get; set; }
        public List<string> Measures { get; set; }
        public Regime Regime { get; set; }
        public List<EventInfo> Events { get; set; }
    }
    public class RelEntry
    {
        public string Category { get; set; }
        public string Subcategory { get; set; }
        public List<EventInfo> Events { get; set; }
    }

    public class RreEntry
    {
        public string Category { get; set; }
        public string Subcategory { get; set; }
        public List<EventInfo> Events { get; set; }
    }

    public class PoiEntryPosition
    {
        public string Position { get; set; }
        public string Segment { get; set; }
        public string CountryIsoCode { get; set; }
        public string DateFromIso { get; set; }
        public string DateToIso { get; set; }
    }

    public class PoiEntry
    {
        public string Category { get; set; }
        public List<string> EvidenceIds { get; set; }
        public List<PoiEntryPosition> Positions { get; set; }
    }

    public class InsEntry
    {
        public string Type { get; set; }
        public string InsolvencyIdNumber { get; set; }
        public string Solicitor { get; set; }
        public string Court { get; set; }
        public string Petitioner { get; set; }
        public string Debt { get; set; }
        public string AccountantInBankruptcyCaseNumber { get; set; }
        public string InsolvencyStartDateIso { get; set; }
        public string InsolvencyEndDateIso { get; set; }
        public string HearingDateIso { get; set; }
        public string PresentedDateOfPetitionIso { get; set; }
        public string GazetteIssueDateIso { get; set; }
        public string AwardDateIso { get; set; }
        public string FirstOrderDateIso { get; set; }
        public List<string> EvidenceIds { get; set; }
    }

    public class SoeEntry
    {
        public string Level { get; set; }
        public string Status { get; set; }
        public List<string> EvidenceIds { get; set; }
    }
}
