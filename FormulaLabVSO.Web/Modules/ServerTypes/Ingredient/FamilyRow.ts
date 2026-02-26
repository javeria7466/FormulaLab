import { fieldsProxy, getLookup, getLookupAsync } from "@serenity-is/corelib";

export interface FamilyRow {
    Id?: number;
    FamilyId?: string;
    FamilyName?: string;
    IsActive?: boolean;
    CreatedOn?: string;
}

export abstract class FamilyRow {
    static readonly idProperty = 'Id';
    static readonly nameProperty = 'FamilyName';
    static readonly localTextPrefix = 'Ingredient.Family';
    static readonly lookupKey = 'Ingredient.Family';

    /** @deprecated use getLookupAsync instead */
    static getLookup() { return getLookup<FamilyRow>('Ingredient.Family') }
    static async getLookupAsync() { return getLookupAsync<FamilyRow>('Ingredient.Family') }

    static readonly deletePermission = 'Family:General';
    static readonly insertPermission = 'Family:General';
    static readonly readPermission = 'Family:General';
    static readonly updatePermission = 'Family:General';

    static readonly Fields = fieldsProxy<FamilyRow>();
}