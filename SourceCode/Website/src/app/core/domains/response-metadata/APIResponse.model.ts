import { ResponseMetaData } from "./responsemetadata.model";

export class APIResponse<T>
{
    public Metadata: ResponseMetaData;
    public Data: T;
}