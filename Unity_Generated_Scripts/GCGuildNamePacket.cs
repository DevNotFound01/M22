// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildNamePacket : IMessage<GCGuildNamePacket>
    {
        private static readonly MessageParser<GCGuildNamePacket> _parser = new MessageParser<GCGuildNamePacket>(() => new GCGuildNamePacket());
        
        public static MessageParser<GCGuildNamePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildNamePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<NameInfo> names_ = new Google.Protobuf.Collections.RepeatedField<NameInfo>();
        public Google.Protobuf.Collections.RepeatedField<NameInfo> Names { get { return names_; } }

        public GCGuildNamePacket Clone() { return new GCGuildNamePacket(this); }

        public GCGuildNamePacket(GCGuildNamePacket other) : this()
        {
            guild_id_ = other.guild_id_;
            name_ = other.name_;
            names_.Add(other.names_);
        }

        public override bool Equals(object other) { return Equals(other as GCGuildNamePacket); }
        
        public bool Equals(GCGuildNamePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildNamePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
