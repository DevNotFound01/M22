// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGCastleSiegePacket : IMessage<GGCastleSiegePacket>
    {
        private static readonly MessageParser<GGCastleSiegePacket> _parser = new MessageParser<GGCastleSiegePacket>(() => new GGCastleSiegePacket());
        
        public static MessageParser<GGCastleSiegePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGCastleSiegePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint empire_;
        public uint Empire
        {
            get { return empire_; }
            set { empire_ = value; }
        }

        private uint tower_count_;
        public uint TowerCount
        {
            get { return tower_count_; }
            set { tower_count_ = value; }
        }

        public GGCastleSiegePacket Clone() { return new GGCastleSiegePacket(this); }

        public GGCastleSiegePacket(GGCastleSiegePacket other) : this()
        {
            empire_ = other.empire_;
            tower_count_ = other.tower_count_;
        }

        public override bool Equals(object other) { return Equals(other as GGCastleSiegePacket); }
        
        public bool Equals(GGCastleSiegePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGCastleSiegePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
