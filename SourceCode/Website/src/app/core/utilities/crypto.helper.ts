import AES from "crypto-js/aes";
import Utf8 from "crypto-js/enc-utf8";

const SECRET_KEY = "SHS.LUL.SECURE.KEY";

export class CryptoHelper {
    /**
     * Encrypt a plain text string
     */
    static encrypt(plainText: string): string {
        return AES.encrypt(plainText, SECRET_KEY).toString();
    }

    /**
     * Decrypt an encrypted string, returns null if decryption fails
     */
    static decrypt(cipherText: string): string | null {
        try {
            const bytes = AES.decrypt(cipherText, SECRET_KEY);
            const decrypted = bytes.toString(Utf8);
            return decrypted || null;
        } catch {
            return null;
        }
    }
}
