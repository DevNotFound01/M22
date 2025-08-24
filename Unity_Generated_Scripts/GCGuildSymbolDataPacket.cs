// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildSymbolDataPacket : IMessage<GCGuildSymbolDataPacket>
    {
        private static readonly MessageParser<GCGuildSymbolDataPacket> _parser = new MessageParser<GCGuildSymbolDataPacket>(() => new GCGuildSymbolDataPacket());
        
        public static MessageParser<GCGuildSymbolDataPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildSymbolDataPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private Google.Protobuf.ByteString image_;
        public Google.Protobuf.ByteString Image
        {
            get { return image_; }
            set { image_ = value; }
        }

        public GCGuildSymbolDataPacket Clone() { return new GCGuildSymbolDataPacket(this); }

        public GCGuildSymbolDataPacket(GCGuildSymbolDataPacket other) : this()
        {
            guild_id_ = other.guild_id_;
            image_ = other.image_;
        }

        public override bool Equals(object other) { return Equals(other as GCGuildSymbolDataPacket); }
        
        public bool Equals(GCGuildSymbolDataPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildSymbolDataPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
