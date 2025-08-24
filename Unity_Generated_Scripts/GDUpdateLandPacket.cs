// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDUpdateLandPacket : IMessage<GDUpdateLandPacket>
    {
        private static readonly MessageParser<GDUpdateLandPacket> _parser = new MessageParser<GDUpdateLandPacket>(() => new GDUpdateLandPacket());
        
        public static MessageParser<GDUpdateLandPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDUpdateLandPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private uint land_id_;
        public uint LandId
        {
            get { return land_id_; }
            set { land_id_ = value; }
        }

        public GDUpdateLandPacket Clone() { return new GDUpdateLandPacket(this); }

        public GDUpdateLandPacket(GDUpdateLandPacket other) : this()
        {
            guild_id_ = other.guild_id_;
            land_id_ = other.land_id_;
        }

        public override bool Equals(object other) { return Equals(other as GDUpdateLandPacket); }
        
        public bool Equals(GDUpdateLandPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDUpdateLandPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
