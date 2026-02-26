import { fieldsProxy, getLookup, getLookupAsync } from "@serenity-is/corelib";

export interface SubFamilyRow {
    Id?: number;
    SubFamilyId?: string;
    FamilyId?: number;
    SubFamilyName?: string;
    IsActive?: boolean;
    CreatedOn?: string;
    FamilyName?: string;
}

export abstract class SubFamilyRow {
    static readonly idProperty = 'Id';
    static readonly nameProperty = 'SubFamilyName';
    static readonly localTextPrefix = 'Ingredient.SubFamily';
    static readonly lookupKey = 'Ingredient.SubFamily';

    /** @deprecated use getLookupAsync instead */
    static getLookup() { return getLookup<SubFamilyRow>('Ingredient.SubFamily') }
    static async getLookupAsync() { return getLookupAsync<SubFamilyRow>('Ingredient.SubFamily') }

    static readonly deletePermission = 'SubFamily';
    static readonly insertPermission = 'SubFamily';
    static readonly readPermission = 'SubFamily';
    static readonly updatePermission = 'SubFamily';

    static readonly Fields = fieldsProxy<SubFamilyRow>();
}