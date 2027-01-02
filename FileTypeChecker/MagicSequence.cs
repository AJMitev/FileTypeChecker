namespace FileTypeChecker
{
    using Exceptions;
    using Extensions;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Linq;

    public sealed class MagicSequence : IEnumerable<byte>
    {
        private readonly byte[] _data;
        private readonly int _bytesToSkip;
        private readonly int _indexToStart;

        public int Length => _data.Length;

        public MagicSequence(byte[] data, int offset) : this(data, offset, 0)
        { }

        public MagicSequence(byte[] data, int bytesToSkip = 0, int indexToStart = 0)
        {
            this._data = data;
            this._bytesToSkip = bytesToSkip;
            this._indexToStart = indexToStart;
        }

        private ReadOnlyCollection<byte> Bytes => _indexToStart == 0 
            ? new ReadOnlyCollection<byte>(_data) 
            : new ReadOnlyCollection<byte>(this.TakeComparableSequence(_data));

        public bool Equals(byte[] buffer) => this.IsMatch(this.GetBytes(buffer));

        public IEnumerator<byte> GetEnumerator()
        {
            foreach (var magicByte in _data)
            {
                yield return magicByte;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }

        public int CountMatchingBytes(byte[] buffer)
        {
            if (buffer is null || buffer.Length == 0)
                throw new InvalidInputException("The byte array should not be null nor empty!");

            return this.Bytes.CountMatchingBytes(this.GetBytes(buffer));
        }

        private ReadOnlyCollection<byte> GetBytes(byte[] bytes)
        {
            if (bytes is null || bytes.Length == 0)
                throw new InvalidInputException("The byte array should not be null nor empty!");

            var result = _indexToStart != 0
            ? this.TakeComparableSequence(bytes)
            : bytes.Skip(_bytesToSkip)
                    .Take(bytes.Length - _bytesToSkip)
                    .ToArray();

            return new ReadOnlyCollection<byte>(result);
        }

        private byte[] TakeComparableSequence(IReadOnlyCollection<byte> bytes)
        {
            if (bytes.Count < _indexToStart)
                return Array.Empty<byte>();

            var first = bytes.Take(_indexToStart)
                .ToList();

            var second = bytes.Skip(_bytesToSkip + first.Count)
                .Take(bytes.Count - (_bytesToSkip + first.Count));

            first.AddRange(second);
            return first.ToArray();
        }

        // High-performance ReadOnlySpan<byte> overloads

        /// <summary>
        /// Checks if the magic sequence equals the provided bytes using ReadOnlySpan for high performance.
        /// </summary>
        /// <param name="buffer">The byte data to compare against.</param>
        /// <returns>True if the sequences match; otherwise, false.</returns>
        public bool Equals(ReadOnlySpan<byte> buffer) => this.IsMatch(this.GetBytes(buffer));

        private bool IsMatch(ReadOnlyCollection<byte> bytes)
        {
            if (bytes.Count == 0)
                return false;

            if (_indexToStart == 0 && bytes.Count < Bytes.Count)
                return false;

            return bytes.SequenceEqual(Bytes);
        }

        /// <summary>
        /// Counts the number of matching bytes using ReadOnlySpan for high performance.
        /// </summary>
        /// <param name="buffer">The byte data to compare against.</param>
        /// <returns>The number of matching bytes.</returns>
        public int CountMatchingBytes(ReadOnlySpan<byte> buffer)
        {
            if (buffer.IsEmpty)
                throw new InvalidInputException("The byte span should not be empty!");

            return this.Bytes.CountMatchingBytes(this.GetBytes(buffer));
        }

        private ReadOnlyCollection<byte> GetBytes(ReadOnlySpan<byte> bytes)
        {
            if (bytes.IsEmpty)
                throw new InvalidInputException("The byte span should not be empty!");

            var result = _indexToStart != 0
                ? this.TakeComparableSequenceSpan(bytes)
                : bytes.Length <= _bytesToSkip
                    ? Array.Empty<byte>()
                    : bytes.Slice(_bytesToSkip, bytes.Length - _bytesToSkip).ToArray();

            return new ReadOnlyCollection<byte>(result);
        }

        private byte[] TakeComparableSequenceSpan(ReadOnlySpan<byte> bytes)
        {
            if (bytes.Length < _indexToStart)
                return Array.Empty<byte>();

            var first = bytes.Slice(0, _indexToStart).ToArray().ToList();
            var secondStart = _bytesToSkip + first.Count;
            var secondLength = bytes.Length - secondStart;
            
            if (secondLength > 0)
            {
                var second = bytes.Slice(secondStart, secondLength).ToArray();
                first.AddRange(second);
            }
            
            return first.ToArray();
        }
    }
}
