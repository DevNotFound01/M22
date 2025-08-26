// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPointsPacket : IMessage<GCPointsPacket>
    {
        private static readonly MessageParser<GCPointsPacket> _parser = new MessageParser<GCPointsPacket>(() => new GCPointsPacket());
        
        public static MessageParser<GCPointsPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPointsPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<long> points_ = new Google.Protobuf.Collections.RepeatedField<long>();
        public Google.Protobuf.Collections.RepeatedField<long> Points { get { return points_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<long> real_points_ = new Google.Protobuf.Collections.RepeatedField<long>();
        public Google.Protobuf.Collections.RepeatedField<long> RealPoints { get { return real_points_; } }

        public GCPointsPacket Clone() { return new GCPointsPacket(this); }

        public GCPointsPacket(GCPointsPacket other) : this()
        {
            points_.Add(other.points_);
            real_points_.Add(other.real_points_);
        }

        public override bool Equals(object other) { return Equals(other as GCPointsPacket); }
        
        public bool Equals(GCPointsPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPointsPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
