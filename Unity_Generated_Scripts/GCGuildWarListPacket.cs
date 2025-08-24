// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildWarListPacket : IMessage<GCGuildWarListPacket>
    {
        private static readonly MessageParser<GCGuildWarListPacket> _parser = new MessageParser<GCGuildWarListPacket>(() => new GCGuildWarListPacket());
        
        public static MessageParser<GCGuildWarListPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildWarListPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint src_guild_id_;
        public uint SrcGuildId
        {
            get { return src_guild_id_; }
            set { src_guild_id_ = value; }
        }

        private uint dst_guild_id_;
        public uint DstGuildId
        {
            get { return dst_guild_id_; }
            set { dst_guild_id_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<WarInfo> wars_ = new Google.Protobuf.Collections.RepeatedField<WarInfo>();
        public Google.Protobuf.Collections.RepeatedField<WarInfo> Wars { get { return wars_; } }

        public GCGuildWarListPacket Clone() { return new GCGuildWarListPacket(this); }

        public GCGuildWarListPacket(GCGuildWarListPacket other) : this()
        {
            src_guild_id_ = other.src_guild_id_;
            dst_guild_id_ = other.dst_guild_id_;
            wars_.Add(other.wars_);
        }

        public override bool Equals(object other) { return Equals(other as GCGuildWarListPacket); }
        
        public bool Equals(GCGuildWarListPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildWarListPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
