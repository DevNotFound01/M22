// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGGuildSymbolCRCPacket : IMessage<CGGuildSymbolCRCPacket>
    {
        private static readonly MessageParser<CGGuildSymbolCRCPacket> _parser = new MessageParser<CGGuildSymbolCRCPacket>(() => new CGGuildSymbolCRCPacket());
        
        public static MessageParser<CGGuildSymbolCRCPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGGuildSymbolCRCPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private uint crc_;
        public uint Crc
        {
            get { return crc_; }
            set { crc_ = value; }
        }

        private uint symbol_size_;
        public uint SymbolSize
        {
            get { return symbol_size_; }
            set { symbol_size_ = value; }
        }

        public CGGuildSymbolCRCPacket Clone() { return new CGGuildSymbolCRCPacket(this); }

        public CGGuildSymbolCRCPacket(CGGuildSymbolCRCPacket other) : this()
        {
            guild_id_ = other.guild_id_;
            crc_ = other.crc_;
            symbol_size_ = other.symbol_size_;
        }

        public override bool Equals(object other) { return Equals(other as CGGuildSymbolCRCPacket); }
        
        public bool Equals(CGGuildSymbolCRCPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGGuildSymbolCRCPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
