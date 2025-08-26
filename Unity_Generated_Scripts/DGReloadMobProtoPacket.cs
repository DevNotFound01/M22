// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGReloadMobProtoPacket : IMessage<DGReloadMobProtoPacket>
    {
        private static readonly MessageParser<DGReloadMobProtoPacket> _parser = new MessageParser<DGReloadMobProtoPacket>(() => new DGReloadMobProtoPacket());
        
        public static MessageParser<DGReloadMobProtoPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGReloadMobProtoPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TMobTable> mobs_ = new Google.Protobuf.Collections.RepeatedField<TMobTable>();
        public Google.Protobuf.Collections.RepeatedField<TMobTable> Mobs { get { return mobs_; } }

        public DGReloadMobProtoPacket Clone() { return new DGReloadMobProtoPacket(this); }

        public DGReloadMobProtoPacket(DGReloadMobProtoPacket other) : this()
        {
            mobs_.Add(other.mobs_);
        }

        public override bool Equals(object other) { return Equals(other as DGReloadMobProtoPacket); }
        
        public bool Equals(DGReloadMobProtoPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGReloadMobProtoPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
