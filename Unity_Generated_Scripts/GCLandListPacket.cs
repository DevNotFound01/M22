// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCLandListPacket : IMessage<GCLandListPacket>
    {
        private static readonly MessageParser<GCLandListPacket> _parser = new MessageParser<GCLandListPacket>(() => new GCLandListPacket());
        
        public static MessageParser<GCLandListPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCLandListPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TBuildingLand> lands_ = new Google.Protobuf.Collections.RepeatedField<TBuildingLand>();
        public Google.Protobuf.Collections.RepeatedField<TBuildingLand> Lands { get { return lands_; } }

        public GCLandListPacket Clone() { return new GCLandListPacket(this); }

        public GCLandListPacket(GCLandListPacket other) : this()
        {
            lands_.Add(other.lands_);
        }

        public override bool Equals(object other) { return Equals(other as GCLandListPacket); }
        
        public bool Equals(GCLandListPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCLandListPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
