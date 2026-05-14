export class ObjectMappingHelper {
    static transform<T>(source: any, destinationClass: new () => T): T {
        const destination = new destinationClass();
        Object.keys(source).forEach(key => {
            // Chuyển đổi key từ camelCase sang PascalCase
            const pascalKey = key.charAt(0).toUpperCase() + key.slice(1);
            destination[pascalKey] = source[key];
        });
        return destination;
    }
}