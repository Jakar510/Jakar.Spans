// Jakar.Spans
// 12/12/2026

namespace Jakar.Extensions;


/// <summary> Text members of <see cref="ValueSpanReader{T}"/> for UTF-16 input (<see cref="char"/>). </summary>
public static class ValueSpanReaderExtensions
{
    extension( ref ValueSpanReader<char> reader )
    {
        /// <summary> Consumes white space (<see cref="char.IsWhiteSpace(char)"/>); returns how many chars. </summary>
        public int SkipWhiteSpace()
        {
            int index = reader.Remaining.IndexOfAnyExceptWhiteSpace();

            int skipped = index < 0
                              ? reader.RemainingCount
                              : index;

            reader.Advance(skipped);
            return skipped;
        }

        /// <summary> Consumes everything up to the next white space (<see cref="char.IsWhiteSpace(char)"/>), returned in <paramref name="values"/>; the white space is <b> not </b> consumed. <see langword="false"/> (nothing consumed) if there is none. </summary>
        public bool TryReadToWhiteSpace( out ReadOnlySpan<char> values )
        {
            ReadOnlySpan<char> remaining = reader.Remaining;
            int                index     = remaining.IndexOfAnyWhiteSpace();

            if ( index < 0 )
            {
                values = default;
                return false;
            }

            values = remaining[..index];
            reader.Advance(index);
            return true;
        }
    }
}
