// Writes one preference cookie. The server builds the complete cookie text, including the encoded
// value and attributes, so the format is defined in one place.
export function write(cookie) {
    document.cookie = cookie;
}
